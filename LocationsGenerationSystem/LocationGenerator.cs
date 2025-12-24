public sealed class LocationGenerator
    {
        private readonly MapSettingsModel _mapSettingsModel;

        private readonly List<ETransitionZoneDirection> _restrictedTransitions = new();
        private readonly List<ETransitionZoneDirection> _allowedTransitions = new();
        private readonly List<ETransitionZoneDirection> _lastTransitionsPath = new();

        private ETransitionZoneDirection _lastTransitRequest;
        private ETransitionZoneDirection _entranceDirection;

        public LocationGenerator(MapSettingsModel mapSettingsModel)
        {
            _mapSettingsModel = mapSettingsModel;
        }

        public bool TryGenerateLocationFloor(ELocationBiomeType biome, Floor floor, int seed, out ArenaNodeData[] arenaNodesData)
        {
            arenaNodesData = null;

            if (floor.Length <= 0)
            {
                DebugTools.LogError("Floor length must be greater than zero.");
                return false;
            }
            
            Random.InitState(seed);
            
            ArenaNodeData[] nodes = new ArenaNodeData[floor.Length];

            if (!TryProcessNodesTransitions(biome, floor, nodes))
            {
                return false;
            }

            if (!TrySetNodesConnections(nodes))
            {
                return false;
            }

            arenaNodesData = nodes;
            return true;
        }

        private bool TryProcessNodesTransitions(ELocationBiomeType biome, Floor floor, ArenaNodeData[] nodes)
        {
            _restrictedTransitions?.Clear();
            _allowedTransitions?.Clear();
            
            for (int i = 0; i < floor.Length; i++)
            {
                MapSettings mapRequest = default;
                EArenaType arenaType = GetArenaType(i, floor.Length);

                if (arenaType == EArenaType.First)
                {
                    if (_lastTransitionsPath is { Count: > 0 })
                    {
                        _lastTransitRequest = _lastTransitionsPath.Last();
                        _entranceDirection = _lastTransitRequest.MirrorDirection();

                        if (!_mapSettingsModel.TryGetMapSettings(biome, _entranceDirection, arenaType, out mapRequest))
                        {
                            DebugTools.LogError($"Biome {biome} {arenaType} Arena Map Settings not found.");
                            return false;
                        }

                        _lastTransitionsPath.Clear();
                    }
                    else
                    {
                        if (!_mapSettingsModel.TryGetMapSettingsByArenaType(biome, arenaType, out mapRequest))
                        {
                            DebugTools.LogError($"Biome {biome} {arenaType} Arena Map Settings not found.");
                            return false;
                        }
                    }

                    nodes[i] = new ArenaNodeData(arenaType, mapRequest);
                    if (!TryGetRandomTransitionDirection(mapRequest.TransitionDirections, out _lastTransitRequest))
                    {
                        return false;
                    }

                    _restrictedTransitions.Add(_lastTransitRequest);
                }
                else if (arenaType == EArenaType.Last)
                {
                    _entranceDirection = _lastTransitRequest.MirrorDirection();
                    if (!_mapSettingsModel.TryGetMapSettings(biome, _entranceDirection, arenaType, out mapRequest))
                    {
                        DebugTools.LogError($"Biome {biome} {arenaType} Arena Map Settings not found.");
                        return false;
                    }

                    nodes[i] = new ArenaNodeData(arenaType, mapRequest);

                    FilterAllowedTransitions(mapRequest);
                    if (!TryGetRandomTransitionDirection(_allowedTransitions, out _lastTransitRequest))
                    {
                        return false;
                    }
                }
                else
                {
                    _entranceDirection = _lastTransitRequest.MirrorDirection();
                    if (!_mapSettingsModel.TryGetMapSettings(biome, _entranceDirection, arenaType, out mapRequest))
                    {
                        DebugTools.LogError($"Biome {biome} {arenaType} Arena Map Settings not found.");
                        return false;
                    }

                    nodes[i] = new ArenaNodeData(arenaType, mapRequest);

                    FilterAllowedTransitions(mapRequest);
                    if (!TryGetRandomTransitionDirection(_allowedTransitions, out _lastTransitRequest))
                    {
                        return false;
                    }
                }

                _lastTransitionsPath.Add(_lastTransitRequest);
            }

            return true;
        }

        private EArenaType GetArenaType(int index, int floorLength)
        {
            if (index == 0)
            {
                return EArenaType.First;
            }

            if (index == floorLength - 1)
            {
                return EArenaType.Last;
            }

            return EArenaType.Standard;
        }

        private bool TryGetRandomTransitionDirection(
            ICollection<ETransitionZoneDirection> directions, out ETransitionZoneDirection direction)
        {
            direction = default;
            if (directions.Count == 0)
            {
                DebugTools.LogError("No allowed directions found.");
                return false;
            }

            int randomIndex = Random.Range(0, directions.Count);
            direction = directions.ElementAt(randomIndex);

            return true;
        }

        private void FilterAllowedTransitions(MapSettings mapSettings)
        {
            _allowedTransitions.Clear();
            _restrictedTransitions.Clear();

            _restrictedTransitions.Add(_lastTransitRequest);
            _restrictedTransitions.Add(_entranceDirection);

            _allowedTransitions.AddRange(
                mapSettings.TransitionDirections.Where(direction => !_restrictedTransitions.Contains(direction)));
        }

        private bool TrySetNodesConnections(ArenaNodeData[] nodes)
        {
            for (int i = 0; i < _lastTransitionsPath.Count; i++)
            {
                ArenaNodeData currentNode = nodes[i];
                ETransitionZoneDirection currentTransition = _lastTransitionsPath[i];

                if (!currentNode.AvailableTransitions.Contains(currentTransition))
                {
                    DebugTools.LogError(
                        $"Node at index {i} (type {currentNode.ArenaType}) is missing {_lastTransitRequest} transition.");
                    return false;
                }

                //Add direction key with null value to use in next floor generation as an entrance from previous arena.
                MapSettings nextSettings = null;
                if (i + 1 < _lastTransitionsPath.Count)
                {
                    nextSettings = nodes[i + 1].MapSettings;
                }

                currentNode.ConnectedTransitions.Add(currentTransition, nextSettings);
            }

            return true;
        }
    }