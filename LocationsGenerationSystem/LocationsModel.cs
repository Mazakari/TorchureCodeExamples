using System;
using RootsOfEmpire.Containers;
using RootsOfEmpire.Data.Game.LevelTransition;
using RootsOfEmpire.Data.PersistentData;
using RootsOfEmpire.Debugging;
using RootsOfEmpire.UI.LocationProgress;
using RootsOfEmpire.Game.Signals;
using UniRx;
using Random = UnityEngine.Random;

namespace RootsOfEmpire.Game.Levels.Locations
{
    public sealed class LocationsModel : IDisposable
    {
        private readonly LocationGenerator _locationGenerator;
        private readonly Location[] _gameLocations;
        private readonly LocationsModelPersistentDataHandler _persistentDataHandler;

        private Location _currentLocation;
        private int _currentLocationIndex;
        private Floor _currentFloor;
        private int _currentFloorSeed;
        private int _currentLocationFloorIndex;
        private ArenaNodeData[] _currentFloorScheme;
        private int _currentLocationArenaIndex;

        private readonly IDisposable _gameOverDisposable;

        public LocationsModel(LocationsRepository locationsRepository, LocationGenerator locationGenerator,
            PersistentDataManager persistentData)
        {
            _locationGenerator = locationGenerator;
            _gameLocations = locationsRepository.Locations;
            _persistentDataHandler = new LocationsModelPersistentDataHandler(persistentData);

            _gameOverDisposable = GameStateSignals.GameOver.Subscribe(_ =>
            {
                ResetLocationsData();
            });

            InitLocations();
        }

        public void Dispose()
        {
            _persistentDataHandler?.Dispose();
            _gameOverDisposable?.Dispose();
        }
        
        public LocationProgressData GetCurrentLocationProgressData()
        {
            string locationName = _currentLocation.LocationName;
            int floorLength = _currentLocation.Floors.Length;
            int currentFloor = _currentLocationFloorIndex + 1;
            int arenaLength = _currentFloor.Length;
            int currentArena = _currentLocationArenaIndex + 1;
            
            LocationProgressData progressData = new(locationName, floorLength, currentFloor, arenaLength, currentArena);
            
            return progressData;
        }
        
        private void InitLocations()
        {
            LoadCurrentLocationData();
            SetCurrentLocationDataAndGenerateFloor();
        }

        public NextArenaData GetNextArenaData()
        {
            NextArenaData data = new();
            if (IsCurrentFloorArenaLast())
            {
                _currentLocationArenaIndex = 0;

                if (IsCurrentFloorLast())
                {
                    _currentLocationFloorIndex = 0;

                    if (IsCurrentLocationLast())
                    {
                        _currentLocationIndex = 0;
                        GenerateFloorForTheFirstLocation();
                        data.IsLastLocationCompleted = true;
                    }
                    else
                    {
                        _currentLocationIndex++;
                        SetCurrentLocationDataAndGenerateFloor();
                    }
                }
                else
                {
                    _currentLocationFloorIndex++;
                    _currentFloor = _currentLocation.Floors[_currentLocationFloorIndex];
                    _currentFloorSeed = Random.Range(int.MinValue, int.MaxValue);
                    GenerateLocationFloorFor(_currentLocation.BiomeType, _currentFloor, _currentFloorSeed);
                }
            }
            else
            {
                _currentLocationArenaIndex++;
            }

            SaveCurrentLocationData();
            data.NextArenaName = GetCurrentArenaName();
            return data;
        }

        public string GetCurrentArenaName()
        {
            return _currentFloorScheme[_currentLocationArenaIndex].MapSettings.MapSceneName;
        }

        public ArenaNodeData GetCurrentArenaNodeData()
        {
            return _currentFloorScheme[_currentLocationArenaIndex];
        }

        private void ResetLocationsData()
        {
            ResetLocationIndexes();
            SetCurrentLocationDataAndGenerateFloor();
            SaveCurrentLocationData();
        }

        private bool IsCurrentFloorArenaLast()
        {
            return _currentLocationArenaIndex >= _currentFloorScheme.Length - 1;
        }

        private bool IsCurrentFloorLast()
        {
            return _currentLocationFloorIndex >= _currentLocation.Floors.Length - 1;
        }

        private bool IsCurrentLocationLast()
        {
            return _currentLocationIndex >= _gameLocations.Length - 1;
        }

        private void GenerateFloorForTheFirstLocation()
        {
            SetCurrentLocationAndFloor();
            GenerateLocationFloorFor(_currentLocation.BiomeType, _currentFloor, _currentFloorSeed);
        }

        private void SetCurrentLocationDataAndGenerateFloor()
        {
            SetCurrentLocationAndFloor();
            GenerateLocationFloorFor(_currentLocation.BiomeType, _currentFloor, _currentFloorSeed);
        }

        private void GenerateLocationFloorFor(ELocationBiomeType biome, Floor floor, int seed)
        {
            if (!_locationGenerator.TryGenerateLocationFloor(biome, floor, seed, out ArenaNodeData[] settings))
            {
                DebugTools.LogError($"Failed to generate location floor: {_currentLocation.BiomeType}");
                return;
            }

            _currentFloorScheme = settings;
        }

        private void SaveCurrentLocationData()
        {
            LocationPersistentData data = new(
                _currentLocationIndex, _currentLocationFloorIndex, _currentLocationArenaIndex, _currentFloorSeed);

            _persistentDataHandler.SaveCurrentLocationData(data);
        }

        private void LoadCurrentLocationData()
        {
            ResetLocationIndexes();

            if (!_persistentDataHandler.TryLoadCurrentLocationData(out LocationPersistentData data))
            {
                return;
            }

            _currentLocationIndex = data.CurrentLocationIndex;
            _currentLocationFloorIndex = data.CurrentLocationFloorIndex;
            _currentLocationArenaIndex = data.CurrentLocationArenaIndex;
            _currentFloorSeed = data.CurrentFloorSeed;
        }

        private void ResetLocationIndexes()
        {
            _currentLocationIndex = 0;
            _currentLocationFloorIndex = 0;
            _currentLocationArenaIndex = 0;
            _currentFloorSeed = Random.Range(int.MinValue, int.MaxValue);
        }

        private void SetCurrentLocationAndFloor()
        {
            _currentLocation = _gameLocations[_currentLocationIndex];
            _currentFloor = _currentLocation.Floors[_currentLocationFloorIndex];
        }
    }
}