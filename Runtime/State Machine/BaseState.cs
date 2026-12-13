// Description : Abstract class for Base state
// Author : Kieran Bishop

using System;

namespace Carethyl.Utils.StateMachine
{
    public abstract class BaseState<EState> where EState : Enum
    {
        public BaseState(EState _key)
        {
            StateKey = _key;
        }

        public EState StateKey { get; private set; }

        public abstract void OnStateSetup();
        public abstract void OnStateEnter();
        public abstract void OnStateExit();
        public abstract void OnStateUpdate();
        public abstract void OnStateFixedUpdate();
        public abstract EState GetNextState();
    }
}
