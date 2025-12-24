using Game.AI.States.Alarm;
using Game.Navigation;
using Game.Weapons.Holders;
using General.CanonicalStateMachine;
using InteractableObjects;
using UniRx;
using UnityEngine;


namespace Game.AI.States.Awareness
{
    /// <summary>
    /// Base AI awareness state 
    /// </summary>
    internal sealed class AwarenessState : State<BotStateContext>
    {
        private NavAgent _navAgent;
        private WeaponHolderProvider _weaponHolder;

        private SwitchAwarenessBehaviourConditions _switchConditions;
        private SwitchAwarenessBehaviourAndView _switchAwarenessAndView;
        private AwarenessStateContext _awarenessStateContext;
        private AwarenessStateMachine _awarenessStateMachine;

        public override void OnEnter()
        {
            _navAgent = _context.NavAgent;
            _weaponHolder = _context.WeaponHolderProvider;
            _switchConditions = new SwitchAwarenessBehaviourConditions(_context);
            _switchAwarenessAndView = new SwitchAwarenessBehaviourAndView(_context, _switchOption, _switchConditions);
            _context.WeaponHolderProvider.DisableWeaponView();

            _context.DetectedTargetsData.TargetCharacterFound += SwitchToVulnerableState;
            _context.DetectedTargetsData.AwarenessLevelChange += ChooseAwarenessBehaviour;
            _context.AlarmActivationData.AlarmActivated += SwitchToMoveToAlarmPointState;

            _awarenessStateContext = new AwarenessStateContext
            {
                ExternalSwitchOption = _switchOption,
                BotStateContext = _context,
                SwitchStateConditions = _switchConditions,
                SwitchStateAndView = _switchAwarenessAndView,
                CurrentWaypoint = default,
            };
            _awarenessStateMachine = new AwarenessStateMachine(_awarenessStateContext);

            if (_context.IsPreviousAwarenessStateInterrupted)
            {
                _awarenessStateMachine.SwitchTo<SetPreviousAwarenessBehaviourState>();
            }
            else
            {
                _awarenessStateMachine.SwitchTo<ChooseAwarenessBehaviourState>();
            }
        }

        public override void OnUpdate()
        {
            _awarenessStateMachine.OnUpdate();

            Vector3 moveDirection = _navAgent.Velocity.normalized;
            Vector3 center = _weaponHolder.WeaponBonePosition;
            Vector3 target = center + moveDirection;
            _context.LookAtObjectTarget.Value = target;
        }

        public override void OnExit()
        {
            _context.DetectedTargetsData.TargetCharacterFound -= SwitchToVulnerableState;
            _context.DetectedTargetsData.AwarenessLevelChange -= ChooseAwarenessBehaviour;
            _context.AlarmActivationData.AlarmActivated -= SwitchToMoveToAlarmPointState;

            _awarenessStateMachine.Stop();
        }

        private void ChooseAwarenessBehaviour()
        {
            if (IsAlerted())
            {
                _context.DetectedTargetsData.AwarenessLevelChange -= ChooseAwarenessBehaviour;
                return;
            }

            _awarenessStateMachine.SwitchTo<ChooseAwarenessBehaviourState>();
        }

        private bool IsAlerted()
        {
            return _context.LastSwitchedState == EAwarenessState.Alerted;
        }

        private void SwitchToVulnerableState()
        {
            _switchOption.SwitchTo<VulnerableState>();
        }

        private void SwitchToMoveToAlarmPointState(IInteractableObject interactable)
        {
            if (_context.CharacterStatus.Id != interactable.LastInteractionBy)
            {
                _switchOption.SwitchTo<MoveToAlarmPointState>();
            }
        }
    }
}