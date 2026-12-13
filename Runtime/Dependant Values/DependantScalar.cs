// Description : Allows multiple scalars to affect a single base value.
// Author : Kieran Bishop

using System;
using System.Collections.Generic;

namespace Carethyl.Utils
{    
    [Serializable]
    public class DependantScalar
    {
        Dictionary<string, float> registeredScalars = new Dictionary<string, float>();
        float baseValue = 1.0f;
        float currentScaledValue = 1.0f;

        /// <summary>
        /// Constructor
        /// </summary>
        public DependantScalar()
        {
            SetBaseValue(1.0f);
        }

        /// <summary>
        /// Parameterised Constructor
        /// </summary>
        /// <param name="_startingBaseValue">Value to set.</param>
        public DependantScalar(float _startingBaseValue)
        {
            SetBaseValue(_startingBaseValue);
        }

        /// <summary>
        /// 'BaseValue' setter.
        /// </summary>
        /// <param name="_newBaseValue">New Base Value.</param>
        public void SetBaseValue(float _newBaseValue)
        {
            // New base value
            baseValue = _newBaseValue;
            
            // Recalculate scaled value.
            RecalculateValue();
        }

        /// <summary>
        /// Scale 'BaseValue' by all registered scalars.
        /// </summary>
        void RecalculateValue()
        {
            // Start with base value
            currentScaledValue = baseValue;
            
            // Iterate through each scalar to adjust base value
            foreach (float scalar in registeredScalars.Values) currentScaledValue *= scalar;
        }

        /// <summary>
        /// 'BaseValue' multiplied by each registered scalar.
        /// <returns>Scaled 'BaseValue'</returns>
        public float Value()
        {
            return currentScaledValue;
        }

        /// <summary>
        /// Register a new scalar.
        /// </summary>
        /// <param name="_id">ID being registered.</param>
        public void Register(string _id, float _scalar, bool _overwriteCurrentValue = false)
        {
            // If permission to overwrite
            if (_overwriteCurrentValue)
            {
                // Set value directly, overwrites previously saved value.
                registeredScalars[_id] = _scalar;
            }

            else if (!registeredScalars.ContainsKey(_id))
            {
                // Add value. Will fail if value already exists.
                registeredScalars.Add(_id, _scalar);
            }

            // Recalculate
            RecalculateValue();
        }

        /// <summary>
        /// Deregister a previously registered scalar.
        /// </summary>
        /// <param name="_id">ID being deregistered.</param>
        public void Deregister(string _id)
        {
            // Remove value
            registeredScalars.Remove(_id);

            // Recalculate
            RecalculateValue();
        }
        
        /// <summary>
        /// Deregister all registered scalars.
        /// </summary>
        public void Reset()
        {
            // Clear scalar list
            registeredScalars.Clear();

            // Reset
            currentScaledValue = baseValue;
        }
    }
}
