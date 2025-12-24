using System;
using System.Collections.Generic;
using Game.Systems.Awareness;

namespace Models.Awareness
{
    /// <summary>
    /// Awareness index bodies handler class 
    /// </summary>
    internal sealed class AwarenessIndexes
    {
        private readonly SortedList<Guid, AwarenessIndexBody> _allIndexes;
        private readonly SortedList<Guid, AwarenessIndexBody> _activeIndexes;
        private readonly SortedList<Guid, AwarenessIndexBody> _inactiveIndexes;

        public IList<AwarenessIndexBody> All => _allIndexes.Values;
        public IList<AwarenessIndexBody> Active => _activeIndexes.Values;
        public IList<AwarenessIndexBody> Inactive => _inactiveIndexes.Values;

        public AwarenessIndexBody this[Guid bodyId] => _allIndexes[bodyId];

        public AwarenessIndexes()
        {
            _allIndexes = new SortedList<Guid, AwarenessIndexBody>();
            _activeIndexes = new SortedList<Guid, AwarenessIndexBody>();
            _inactiveIndexes = new SortedList<Guid, AwarenessIndexBody>();
        }

        public void Add(AwarenessIndexBody body)
        {
            _allIndexes.TryAdd(body.Id, body);

            if (body.IsActive)
            {
                _activeIndexes.TryAdd(body.Id, body);
            }
            else
            {
                _inactiveIndexes.TryAdd(body.Id, body);
            }
        }

        public void OnIndexComponentDeactivated(AwarenessIndexBody body)
        {
            _activeIndexes.Remove(body.Id);
            _inactiveIndexes.TryAdd(body.Id, body);
        }

        public void OnIndexComponentActivated(AwarenessIndexBody body)
        {
            _inactiveIndexes.Remove(body.Id);
            _activeIndexes.TryAdd(body.Id, body);
        }

        public void OnIndexComponentDestroyed(AwarenessIndexBody body)
        {
            _allIndexes.Remove(body.Id);
            _activeIndexes.Remove(body.Id);
            _inactiveIndexes.Remove(body.Id);
        }

        public void Clear()
        {
            _allIndexes.Clear();
            _activeIndexes.Clear();
            _inactiveIndexes.Clear();
        }
    }
}