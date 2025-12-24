using GameResources.Bots.StateMachine.Awareness;
using UnityEngine;

namespace Game.AI.States.Awareness
{
    /// <summary>
    /// Class handles selection between AI awareness states
    /// </summary>
    internal class SwitchAwarenessBehaviourConditions
    {
        private const float _SwitchToStateDelay = 1f;
        private const float _DefaultMoveSpeedFactor = 1f;
        
        private readonly BotStateContext _botStateContext;

        private readonly Vector2 _enterCuriousStateRange;
        private readonly Vector2 _enterWorriedStateRange;
        private readonly Vector2 _enterAlertedStateRange;

        public float SwitchToStateDelay => _SwitchToStateDelay;
        public float DefaultMoveSpeedFactor => _DefaultMoveSpeedFactor;
        
        public SwitchAwarenessBehaviourConditions(BotStateContext botStateContext)
        {
            _botStateContext = botStateContext;

            AwarenessStateMachineConfig awarenessStateMachineConfig = _botStateContext.AwarenessStateMachineConfig;

            _enterCuriousStateRange = awarenessStateMachineConfig.CuriousStateParameters.EnterStateRange;
            _enterWorriedStateRange = awarenessStateMachineConfig.WorriedStateParameters.EnterStateRange;
            _enterAlertedStateRange = awarenessStateMachineConfig.AlertedStateParameters.EnterStateRange;
        }

        public EAwarenessState TryGetStateForCurrentConditions()
        {
            EAwarenessState awareness = EAwarenessState.None;
            if (IsAlertedStateConditionsMet())
            {
                awareness = EAwarenessState.Alerted;
            }
            else if (IsWorriedStateConditionsMet())
            {
                awareness = EAwarenessState.Worried;
            }
            else if (IsCuriousStateConditionsMet())
            {
                awareness = EAwarenessState.Curious;
            }
        
            return awareness;
        }
        
        private bool IsAlertedStateConditionsMet()
        {
            float awarenessLevel = _botStateContext.Awareness.Value;
            return awarenessLevel >= _enterAlertedStateRange.x;
        }
        
        private bool IsWorriedStateConditionsMet()
        {
            float awarenessLevel = _botStateContext.Awareness.Value;
            return awarenessLevel >= _enterWorriedStateRange.x && awarenessLevel <= _enterWorriedStateRange.y;
        }
        
        private bool IsCuriousStateConditionsMet()
        {
            float awarenessLevel = _botStateContext.Awareness.Value;
            return awarenessLevel >= _enterCuriousStateRange.x && awarenessLevel <= _enterCuriousStateRange.y;
        }
    }
}