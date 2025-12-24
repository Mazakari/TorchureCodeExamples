using System;
using RootsOfEmpire.Data.Game.LevelTransition;
using RootsOfEmpire.Game.Signals;
using UniRx;

namespace RootsOfEmpire.Game.Levels.Locations
{
    public sealed class LocationTransitionsHandler : IDisposable
    {
        private readonly LocationsModel _locationsModel;

        private readonly IDisposable _arenaTransitionDisposable;

        public LocationTransitionsHandler(LocationsModel locationsModel)
        {
            _locationsModel = locationsModel;

            _arenaTransitionDisposable = MapSignals.ArenaTransitionCommenced.Subscribe(MoveToNewArena);
        }

        public void Dispose()
        {
            _arenaTransitionDisposable?.Dispose();
        }

        private void MoveToNewArena(ArenaTransitionData data)
        {
            NextArenaData nextArenaData = _locationsModel.GetNextArenaData();
            GameStateMachineContext context = new()
            {
                IsGameComplete = nextArenaData.IsLastLocationCompleted,
                SceneToLoadName = nextArenaData.NextArenaName
            };
            
            GameStateSignals.GameStateTransitionStarted?.Execute(context);          
        }
    }
}