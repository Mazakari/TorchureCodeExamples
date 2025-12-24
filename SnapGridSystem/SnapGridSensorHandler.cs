using System;
using RootsOfEmpire.Game.Player.Sensors;
using RootsOfEmpire.Utils;
using UniRx;
using UnityEngine;


namespace RootsOfEmpire.Game.SnapGrid
{
    /// <summary>
    /// Sensor for characters to handle interaction with snap navigation grid entities
    /// </summary>
    public class SnapGridSensorHandler : IDisposable
    {
        private readonly SnapGridEntitySensor _snapEntityGridSensor;

        private readonly ReactiveProperty<Vector2> _directionInput;

        public SnapGridSensorHandler(SnapGridEntitySensor snapEntityGridSensor, ReactiveProperty<Vector2> directionInput)
        {
            _snapEntityGridSensor = snapEntityGridSensor;
            _directionInput = directionInput;

            _snapEntityGridSensor.OnSnapGridEntityContact += PushEntity;
        }

        public void Dispose()
        {
            _snapEntityGridSensor.OnSnapGridEntityContact -= PushEntity;
        }

        private void PushEntity(SnapNavigationGridComponent entity, Vector2 contactPoint)
        {
            Vector2 directionInput = _directionInput.Value;
            if (directionInput == Vector2.zero)
            {
                return;
            }

            Vector2 directionToContact = contactPoint - (Vector2)_snapEntityGridSensor.transform.position;
            Vector2 clampedDirectionToEntity = directionToContact.ToClampedAxisDirection();
            Vector2 clampedDirectionInput = directionInput.ToClampedAxisDirection();

            float directionDot2D = DotProductUtils.GetDirectionDot2D(clampedDirectionToEntity, clampedDirectionInput);
            if (directionDot2D < 0.5f)
            {
                return;
            }

            if (entity.TryMoveEntityInDirection(directionInput))
            {
            }
        }
    }
}