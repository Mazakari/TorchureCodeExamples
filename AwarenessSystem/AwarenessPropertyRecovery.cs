using Game.Systems.ResourceRecovery;
using RootsOfEmpire.Game.Systems.ResourceRecovery.Base;
using UniRx;
using UnityEngine;

namespace RootsOfEmpire.Game.Systems.ResourceRecovery
{
    /// <summary>
    /// AI awareness property handler class
    /// </summary>
    public class AwarenessPropertyRecovery : PropertyRecoveryBase
    {
        private readonly float _amount;
        private readonly float _stopDropThreshold;
        
        private readonly ReactiveProperty<float> _resource;

        public AwarenessPropertyRecovery(PropertyRecoveryInitData data) : base(data.CoroutineRunner, data.Rate)
        {
            _amount = data.Amount;
            _stopDropThreshold = data.MaxValue;
            _resource = data.Resource;
        }

        public void BeginRecovery()
        {
            BeginRecoveryLoop();
        }

        public void StopRecovery()
        {
            StopRecoveryLoop();
        }
        
        protected override void RecoverAmount()
        {
            if (ResourceValueNullOrReachedStopThreshold())
            {
                StopRecoveryLoop();
                return;
            }

            if (ResourceValueIsMinimal())
            {
                return;
            }

            float toDrop = CalculateDropAmount();
            _resource.Value -= toDrop;
        }

        private bool ResourceValueNullOrReachedStopThreshold()
        {
            return !_resource.HasValue || _resource.Value >= _stopDropThreshold;
        }

        private bool ResourceValueIsMinimal()
        {
            return _resource.Value <= 0.01f;
        }

        private float CalculateDropAmount()
        {
            float toDrop = _resource.Value - _amount;
            if (toDrop < 0.01f)
            {
                toDrop = _amount - Mathf.Abs(toDrop);
            }
            else
            {
                toDrop = _amount;
            }

            return toDrop;
        }
    }
}