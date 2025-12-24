using System;
using Models.Awareness;
using UnityEngine;
using VContainer;

namespace Game.Systems.Awareness
{
    /// <summary>
    /// Component for awareness body that affects AI awareness level
    /// </summary>
    public class AwarenessIndexBody : MonoBehaviour
    {
        public event Action OnIndexActivated;
        public event Action OnIndexDeactivated;
        public event Action OnIndexDestroyed;

        private readonly Guid _id = Guid.NewGuid();

        [SerializeField] private Collider2D _bodyCollider;
        [SerializeField] private bool _isDestroyedWithParent;
        [SerializeField] private bool _isActiveOnStart;
        [SerializeField] private bool _isHighAwarenessBody;
        [SerializeField] private Transform _indexBodyParent;
        [MinAttribute(0.01f)]
        [SerializeField] private float _index;
        [SerializeField] private bool _isPlayer;

        private bool _isActive;
        private IAwarenessIndexActivator[] _indexActivators;
        private IAwarenessIndexDeactivator[] _indexDeactivators;
        private IUnParentable[] _indexUnParentables;

        private AwarenessIndexesModel _awarenessIndexModel;

        public Vector3 Position => transform.position;
        public bool IsHighAwarenessBody => _isHighAwarenessBody;
        public float Index => _index;
        public Guid Id => _id;
        public bool IsActive => _isActive;
        public bool IsPlayer => _isPlayer;
        public Guid OwnerId { get; set; }

        [Inject]
        private void Construct(AwarenessIndexesModel awarenessIndexModel)
        {
            _awarenessIndexModel = awarenessIndexModel;
            _awarenessIndexModel.Add(this);

            InitCollider();
            InitIndexStateChangeCallbacks();
        }

        private void OnDestroy()
        {
            UnsubscribeIndexStateChangeCallbacks();

            OnIndexDestroyed?.Invoke();
        }

        private void InitCollider()
        {
            if (_bodyCollider == null)
            {
                Debug.LogError("Awareness body collider reference is null");
                return;
            }

            _bodyCollider.isTrigger = true;
            _bodyCollider.enabled = false;
            // DEBUG
            string parentName = transform.parent.name;
            gameObject.name = $"{parentName}_AwarenessIndexBody";
        }

        private void InitIndexStateChangeCallbacks()
        {
            InitIndexActivators();
            InitIndexDeactivator();
            InitIndexUnParent();

            if (_isActiveOnStart)
            {
                ActivateIndex();
            }
        }

        private void ActivateIndex()
        {
            if (_isActive)
            {
                return;
            }

            _isActive = true;
            _bodyCollider.enabled = true;
            OnIndexActivated?.Invoke();
        }

        private void DeactivateIndex()
        {
            if (_isActive == false)
            {
                return;
            }

            _isActive = false;
            _bodyCollider.enabled = false;
            OnIndexDeactivated?.Invoke();
        }

        private void UnParent()
        {
            if (_isDestroyedWithParent || transform.parent == null)
            {
                return;
            }

            ActivateIndex();
            transform.SetParent(null);
        }

        private void UnsubscribeIndexStateChangeCallbacks()
        {
            if (_indexActivators != null)
            {
                foreach (IAwarenessIndexActivator indexActivator in _indexActivators)
                {
                    indexActivator.OnActivateIndex -= ActivateIndex;
                }
            }

            if (_indexDeactivators != null)
            {
                foreach (IAwarenessIndexDeactivator indexDeactivator in _indexDeactivators)
                {
                    indexDeactivator.OnDeactivateIndex -= DeactivateIndex;
                }
            }

            if (_indexUnParentables != null)
            {
                foreach (IUnParentable indexUnParentable in _indexUnParentables)
                {
                    indexUnParentable.OnParentDestroy -= UnParent;
                }
            }
        }

        private void InitIndexActivators()
        {
            _indexActivators = _indexBodyParent.GetComponentsInChildren<IAwarenessIndexActivator>();
            if (_indexActivators == null || _indexActivators.Length == 0)
            {
                return;
            }

            foreach (IAwarenessIndexActivator indexActivator in _indexActivators)
            {
                indexActivator.OnActivateIndex += ActivateIndex;
            }
        }

        private void InitIndexDeactivator()
        {
            _indexDeactivators = _indexBodyParent.GetComponentsInChildren<IAwarenessIndexDeactivator>();
            if (_indexDeactivators == null || _indexDeactivators.Length == 0)
            {
                return;
            }

            foreach (IAwarenessIndexDeactivator indexDeactivator in _indexDeactivators)
            {
                indexDeactivator.OnDeactivateIndex += DeactivateIndex;
            }
        }

        private void InitIndexUnParent()
        {
            _indexUnParentables = _indexBodyParent.GetComponentsInChildren<IUnParentable>();
            if (_indexUnParentables == null || _indexUnParentables.Length == 0)
            {
                return;
            }

            foreach (IUnParentable indexUnParentable in _indexUnParentables)
            {
                indexUnParentable.OnParentDestroy += UnParent;
            }
        }
    }
}