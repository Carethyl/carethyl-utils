// Description : Generic state machine
// Author : Carethyl

using System.Collections.Generic;
using System;
using UnityEngine;

namespace Carethyl.Utils.StateMachine
{
    public abstract class StateMachine<EState> : MonoBehaviour where EState : Enum
    {
        protected Dictionary<EState, BaseState<EState>> States = new Dictionary<EState, BaseState<EState>>();
        public BaseState<EState> PreviousState { get; private set; }
        public BaseState<EState> CurrentState { get; private set; }
        protected bool isTransitioningState = false;
        protected bool runInUpdate = false;
        protected bool runInFixedUpdate = false;

        public void InitialiseStates(BaseState<EState> _initialState)
        {
            foreach (KeyValuePair<EState, BaseState<EState>> state in States)
            {
                state.Value.OnStateSetup();
            }

            PreviousState = _initialState;
            CurrentState = _initialState;
        }

        void Start()
        {
            if (CurrentState != null)
            {
                CurrentState.OnStateEnter();
            }
        }

        void Update()
        {
            if (runInUpdate) CallUpdateState();
        }

        void FixedUpdate()
        {
            if (runInFixedUpdate) CallFixedUpdateState();
        }

        public void CallUpdateState()
        {
            // NRE
            if (CurrentState == null) return;
            
            // Get next state
            EState nextStateKey = CurrentState.GetNextState();

            // Call 'OnStateUpdate()' in current state
            if (!isTransitioningState && nextStateKey.Equals(CurrentState.StateKey)) CurrentState.OnStateUpdate();

            // Transition to next state
            else if (!isTransitioningState) TransitionToState(nextStateKey);
        }

        public void CallFixedUpdateState()
        {
            // NRE
            if (CurrentState == null) return;
            
            // Get next state
            EState nextStateKey = CurrentState.GetNextState();

            // Call 'OnStateFixedUpdate()' in current state
            if (!isTransitioningState && nextStateKey.Equals(CurrentState.StateKey)) CurrentState.OnStateFixedUpdate();

            // Transition to next state
            else if (!isTransitioningState) TransitionToState(nextStateKey);
        }

        public void TransitionToState(EState _nextStateKey)
        {
            // Begin state transition
            isTransitioningState = true;

            // Update previous state
            PreviousState = CurrentState;
            
            // Exit current state
            CurrentState.OnStateExit();
            
            // Enter next state
            CurrentState = States[_nextStateKey];
            CurrentState.OnStateEnter();

            // Finish state transition
            isTransitioningState = false;
        }
    }
}