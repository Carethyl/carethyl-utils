// Description : Bind a value from a target object to the return of 'Value()'.
// Author : Kieran Bishop

using System;
using System.Reflection;
using UnityEngine;

namespace Carethyl.Utils.Bindings
{
    public abstract class ValueBindingComponent<T> : MonoBehaviour
    {
        [Header("Object Binding")]
        public UnityEngine.Object TargetObject;
        [HideInInspector] public string BaseMemberName;

        // Value binding
        FieldInfo cachedField;
        PropertyInfo cachedProperty;
        Func<T> valueGetter;

        /// <summary>
        /// Setup binding to value to listen for.
        /// </summary>
        protected void InitialiseBinding()
        {
            // NRE check
            if (TargetObject == null || string.IsNullOrEmpty(BaseMemberName)) return;

            // Set type and flags to search for value
            Type type = TargetObject.GetType();
            BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            // Get value from field
            cachedField = type.GetField(BaseMemberName, flags);
            if (cachedField != null)
            {
                valueGetter = () => (T)cachedField.GetValue(TargetObject);
                return;
            }

            // Get value from property
            cachedProperty = type.GetProperty(BaseMemberName, flags);
            if (cachedProperty != null)
            {
                valueGetter = () => (T)cachedProperty.GetValue(TargetObject);
            }
        }

        /// <summary>
        /// Get the value through the binding.
        /// </summary>
        /// <returns>Target value if binding was successful. '0.0f' Otherwise.</returns>
        public T Value()
        {
            // Ensure value getter exists
            if (valueGetter == null)
            {
                Debug.LogWarning("FloatBindingComponent::Value() - Unable to get bound value.");
                return default;    
            }
            
            // Return value
            return valueGetter.Invoke();
        }

        /// <summary>
        /// Called once before Start
        /// </summary>
        void Awake()
        {
            InitialiseBinding();
        }
    }
}