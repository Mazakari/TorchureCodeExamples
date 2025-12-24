using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Debugging;
using DG.Tweening;
using Game.Navigation;
using RootsOfEmpire.Debugging;
using RootsOfEmpire.Effects;
using RootsOfEmpire.FireEngine;
using RootsOfEmpire.Game.AbstractLayer;
using RootsOfEmpire.Game.Systems.SnapGrid;
using RootsOfEmpire.Services;
using RootsOfEmpire.Utils;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Assertions;
using VContainer;


namespace RootsOfEmpire.Game.SnapGrid
{
    /// <summary>
    /// Component for game interactable object should be snapped to the navigation grid tiles 
    /// </summary>
    public class SnapNavigationGridComponent : SnapGridEntityComponentBase, IHaveId
    {
        [Header("DEBUG")]
        [SerializeField] [ReadOnly] private SnapGridEntityPhysicBody _bodyInstance;

        [SerializeField] private bool _isPassableForBot;
        [SerializeField] private bool _isStaticEntity;
        [SerializeField] private SnapGridPhysicBodyProperty _physicBodyPrefab;

        private SnapGridEntityService _snapGridEntityService;
        private SnapGridSystem _snapGridSystem;

        private IDisposable _propPositionDisposable;
        private CancellationTokenSource _onEnableTokenSource;

        private Tween _moveTween;
        private SnapGridSettings _snapGridSettings;

        public int ID { get; private set; }
        public SnapGridEntityPhysicBody PhysicBody => _bodyInstance;
        public bool IsStaticEntity => _isStaticEntity;

        [Inject]
        private void Construct(SnapGridEntityService snapGridEntityService, SnapGridSystem snapGridSystem,
            SnapGridSettings snapGridSettings)
        {
            _snapGridSettings = snapGridSettings;
            _snapGridEntityService = snapGridEntityService;
            _snapGridSystem = snapGridSystem;

            ID = EntitiesManager.RegisterEntity(this);

            _snapGridSystem.RegisterGridEntity(this);
        }

        protected override async void OnEnable()
        {
            base.OnEnable();

            _onEnableTokenSource = new CancellationTokenSource();
            await UniTask.WaitUntil(() => _snapGridSystem != null, PlayerLoopTiming.Update, _onEnableTokenSource.Token);
            _onEnableTokenSource.Dispose();

            SetViewSpriteNormalizedPivot();

            SpawnAndInitPhysicBody();

            if (!_snapGridSystem.TryOccupyDimensionCoordinates(this, out Vector2Int[] occupiedCoordinates))
            {
                DebugTools.LogError($"Failed to find valid snap grid coordinates for {name}!");
                return;
            }

            MoveToCoordinates(occupiedCoordinates);
            SendViewToPhysicBody();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
        
            UnregisterGridEntity();
            _onEnableTokenSource?.Dispose();
            _propPositionDisposable?.Dispose();
        }

        public bool TryMoveEntityInDirection(Vector2 direction)
        {
            if (direction == Vector2.zero)
            {
                return false;
            }

            Vector2Int clampedAxisDirection = direction.ToClampedAxisDirection();
            var newCoordinates = new Vector2Int[_bodyInstance.OccupiedCoordinates.Length];
            for (var i = 0; i < newCoordinates.Length; i++)
            {
                Vector2Int currentCoordinate = _bodyInstance.OccupiedCoordinates[i];
                newCoordinates[i] = currentCoordinate + clampedAxisDirection;
            }

            if (!_snapGridSystem.TryOccupyCoordinatesInDirection(this, newCoordinates, clampedAxisDirection))
            {
                return false;
            }

            MoveToCoordinates(newCoordinates);

            return true;
        }

        public void MoveToCoordinates(Vector2Int[] newCoordinates)
        {
            _bodyInstance.SetNewCoordinates(newCoordinates);
            SendViewToPhysicBody();
        }

        public void UnregisterGridEntity()
        {
            _snapGridSystem?.UnregisterGridEntity(this);

            if (_bodyInstance == null)
            {
                return;
            }

            _bodyInstance.Release();
            _bodyInstance = null;
        }

        private void SendViewToPhysicBody()
        {
            var spritePivotOffset = new Vector2(_bodyInstance.transform.position.x,
                _bodyInstance.transform.position.y + _viewSpriteNormalizedPivot.y);

            _moveTween?.Kill();
            _moveTween = DOVirtual.Float(0, 1, _snapGridSettings.ViewMoveDuration, (x) =>
                {
                    transform.position = Vector3.Lerp(transform.position, spritePivotOffset, x);
                })
                .SetEase(_snapGridSettings.ViewMoveEase);
        }

        private void SpawnAndInitPhysicBody()
        {
            if (string.IsNullOrEmpty(_physicBodyPrefab.PropertyId))
            {
                DebugTools.LogError("SnapGridEntityPhysicBody prefab ID null or empty");
                return;
            }

            _bodyInstance = _snapGridEntityService?.CreatePhysicBody(_physicBodyPrefab.PropertyId, transform.position,
                Quaternion.identity, name);

            if (_bodyInstance == null)
            {
                return;
            }

            var newBodySize = new Vector2Int(_bodyDimensions.x, _bodyDimensions.y);
            _bodyInstance.SetPhysicBodyDimensions(newBodySize, _viewPivotOffsetY);
            _bodyInstance.SetParentSnapGridEntity(this);
            _bodyInstance.SetInitialPivotCoordinate(transform.position);
        }

        protected override void OnValidate()
        {
            base.OnValidate();

            if (!DebugLogInfo.IsConsoleMessagesEnabled)
            {
                return;
            }

            Assert.IsNotNull(_physicBodyPrefab, "Physic body prefab is null");
        }
    }
}