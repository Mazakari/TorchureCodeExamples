using System.Collections.Generic;
using RootsOfEmpire.Debugging;
using RootsOfEmpire.UI.Base;
using UniRx;


namespace RootsOfEmpire.Game.SnapGrid
{
    public class SnapGridModel : Model
    {
        private readonly ReactiveDictionary<int, SnapNavigationGridComponent> _gridEntities =
            new ReactiveDictionary<int, SnapNavigationGridComponent>();

        public ReactiveDictionary<int, SnapNavigationGridComponent> GridEntities => _gridEntities;

        public void RegisterGridEntity(SnapNavigationGridComponent snapNavigationGrid)
        {
            _gridEntities.TryAdd(snapNavigationGrid.ID, snapNavigationGrid);
        }

        public void UnregisterGridEntity(SnapNavigationGridComponent snapNavigationGrid)
        {
            if (!_gridEntities.Remove(snapNavigationGrid.ID))
            {
                DebugTools.LogError($"Grid entity {snapNavigationGrid.ID} is not registered");
            }
        }

        public bool TryGetEntities(int checkerId, List<int> occupiersId, out List<SnapNavigationGridComponent> entities)
        {
            entities = new List<SnapNavigationGridComponent>();

            foreach (int id in occupiersId)
            {
                if (!_gridEntities.TryGetValue(id, out SnapNavigationGridComponent entity))
                {
                    return false;
                }

                if (checkerId == entity.ID)
                {
                    continue;
                }

                entities.Add(entity);
            }

            return entities.Count > 0;
        }
    }
}