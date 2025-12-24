using System;
using System.Collections.Generic;
using System.Linq;
using RootsOfEmpire.Debugging;
using RootsOfEmpire.Game.Navigation;
using RootsOfEmpire.Game.Signals;
using RootsOfEmpire.Game.SnapGrid;
using RootsOfEmpire.Utils;
using UniRx;
using UnityEngine;


namespace RootsOfEmpire.Game.Systems.SnapGrid
{
    /// <summary>
    /// Class handles tiles occupation and deoccupation for snap navigation grid entities 
    /// </summary>
    public class SnapGridSystem : IDisposable
    {
        private readonly SnapGridModel _snapGridModel;
        private readonly LevelMap _levelMap;
        private readonly ChainMoveService _chainMoveService;
        private readonly int _maximumChainStackLength;

        private readonly IDisposable _observeRemoveEntityDisposable;

        public SnapGridSystem(SnapGridSettings snapGridSettings, SnapGridModel snapGridModel, LevelMap levelMap)
        {
            _maximumChainStackLength = snapGridSettings.MaximumChainMoveStack;
            _snapGridModel = snapGridModel;
            _levelMap = levelMap;
            _chainMoveService = new ChainMoveService(_snapGridModel, _levelMap);

            _observeRemoveEntityDisposable = _snapGridModel.GridEntities.ObserveRemove()
                .Subscribe(removeEvent => DeOccupyEntityNavigationCells(removeEvent.Value));
        }

        public void Dispose()
        {
            _observeRemoveEntityDisposable?.Dispose();
        }

        public bool TryOccupyDimensionCoordinates(SnapNavigationGridComponent snapNavigationGrid, out Vector2Int[] occupiedCoordinates)
        {
            return TryOccupyNavigationCells(snapNavigationGrid, out occupiedCoordinates);
        }

        public bool TryOccupyCoordinatesInDirection(SnapNavigationGridComponent entity, Vector2Int[] newCoordinates, Vector2Int direction)
        {
            if (_levelMap.BakedMap.IsCoordinatesImpassable(newCoordinates, entity.ID, out List<int> occupiersIds))
            {
                return false;
            }

            if (_snapGridModel.TryGetEntities(entity.ID, occupiersIds, out List<SnapNavigationGridComponent> coordinateOccupiers))
            {
                Stack<ChainMoveStackData> allChainedMoves = new Stack<ChainMoveStackData>();

                if (coordinateOccupiers.Count > _maximumChainStackLength)
                {
                    return false;
                }

                foreach (SnapNavigationGridComponent occupier in coordinateOccupiers)
                {
                    if (occupier.IsStaticEntity)
                    {
                        return false;
                    }

                    if (!_chainMoveService.TryChainedMoveInDirection(occupier, direction, out Stack<ChainMoveStackData> chainedMoves))
                    {
                        return false;
                    }

                    allChainedMoves = new Stack<ChainMoveStackData>(allChainedMoves.Union(chainedMoves).Reverse());
                }

                if (allChainedMoves.Count == 0 || allChainedMoves.Count > _maximumChainStackLength)
                {
                    return false;
                }

                foreach (ChainMoveStackData stackData in allChainedMoves)
                {
                    SnapNavigationGridComponent snapNavigationGridEntity = stackData.Entity;
                    Vector2Int[] stackDataCurrentCoordinates = stackData.Entity.PhysicBody.OccupiedCoordinates;
                    Vector2Int[] stackDataNewCoordinates = stackData.NewCoordinates;

                    _levelMap.BakedMap.DeOccupyEntityNavigationCells(stackDataCurrentCoordinates);
                    _levelMap.BakedMap.OccupyNewCells(snapNavigationGridEntity, stackDataNewCoordinates);
                    stackData.Entity.MoveToCoordinates(stackDataNewCoordinates);
                }
            }

            Vector2Int[] currentCoordinates = entity.PhysicBody.OccupiedCoordinates;
            _levelMap.BakedMap.DeOccupyEntityNavigationCells(currentCoordinates);
            _levelMap.BakedMap.OccupyNewCells(entity, newCoordinates);

            return true;
        }

        public Vector2Int WorldToCell(Vector3 position)
        {
            return _levelMap.WorldToCell(position);
        }

        public void RegisterGridEntity(SnapNavigationGridComponent entity)
        {
            _snapGridModel?.RegisterGridEntity(entity);
        }

        public void UnregisterGridEntity(SnapNavigationGridComponent entity)
        {
            _snapGridModel?.UnregisterGridEntity(entity);
        }

        private void DeOccupyEntityNavigationCells(SnapNavigationGridComponent entity)
        {
            _levelMap.BakedMap.DeOccupyEntityNavigationCells(entity.PhysicBody.OccupiedCoordinates);
        }

        private bool TryOccupyNavigationCells(SnapNavigationGridComponent snapNavigationGrid, out Vector2Int[] occupiedCoordinates)
        {
            occupiedCoordinates = null;

            if (snapNavigationGrid.PhysicBody == null)
            {
                DebugTools.LogError($"No phys body for {snapNavigationGrid.name}");
                return false;
            }

            Vector2Int pivotCell = snapNavigationGrid.PhysicBody.PivotCoordinate;
            Vector2Int entityDimension = snapNavigationGrid.GridDimensions;
            Vector2Int entityCoordinate = SnapGridUtils.GetLeftBottomCellCoordinate(pivotCell, entityDimension);

            occupiedCoordinates = _levelMap.BakedMap.OccupyCurrentNavigationCells(snapNavigationGrid, entityCoordinate, entityDimension);

            if (occupiedCoordinates is not
                {
                    Length: > 0,
                })
            {
                return false;
            }

            MapSignals.NavigationCellsOccupiedByProp?.Execute();
            return true;
        }
    }
}