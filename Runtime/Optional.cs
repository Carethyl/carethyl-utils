// Description : Allows any value to be made "optional" by setting its state in the inspector.
// Author : aarthificial - https://www.youtube.com/watch?v=uZmWgQ7cLNI

using UnityEngine;
using System;

namespace Carethyl.Utils
{
    [Serializable]
    public struct Optional<T>
    {
        [SerializeField] bool enabled;
        [SerializeField] T value;

        /// <summary>
        /// Parameterised Constructor
        /// </summary>
        /// <param name="_initialValue">Initial value to set.</param>
        public Optional(T _initialValue)
        {
            enabled = true;
            value = _initialValue;
        }

        public bool Enabled => enabled;
        public T Value => value;
    }
}
