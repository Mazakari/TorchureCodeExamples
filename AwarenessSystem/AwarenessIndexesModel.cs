using System;
using System.Collections.Generic;
using Game.Systems.Awareness;

namespace Models.Awareness
{
    /// <summary>
    /// Model containing all awareness index bodies
    /// </summary>
    public sealed class AwarenessIndexesModel
    {
        private readonly AwarenessIndexes _indexes;

        public IList<AwarenessIndexBody> AllIndexes => _indexes.All;
        public IList<AwarenessIndexBody> ActiveIndexes => _indexes.Active;
        public IList<AwarenessIndexBody> InactiveIndexes => _indexes.Inactive;

        public AwarenessIndexesModel()
        {
            _indexes = new AwarenessIndexes();
        }

        public AwarenessIndexBody GetAwarenessIndexBody(Guid bodyId) => _indexes[bodyId];

        public void Add(AwarenessIndexBody body)
        {
            void OnIndexComponentActivated()
            {
                _indexes.OnIndexComponentActivated(body);
            }

            void OnIndexComponentDeactivated()
            {
                _indexes.OnIndexComponentDeactivated(body);
            }

            void OnIndexComponentDestroyed()
            {
                body.OnIndexActivated -= OnIndexComponentActivated;
                body.OnIndexDeactivated -= OnIndexComponentDeactivated;
                body.OnIndexDestroyed -= OnIndexComponentDestroyed;

                _indexes.OnIndexComponentDestroyed(body);
            }

            body.OnIndexActivated += OnIndexComponentActivated;
            body.OnIndexDeactivated += OnIndexComponentDeactivated;
            body.OnIndexDestroyed += OnIndexComponentDestroyed;

            _indexes.Add(body);
        }
    }
}