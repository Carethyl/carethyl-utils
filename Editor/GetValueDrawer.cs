// Description : Custom property drawer to get the float values of a target object.
// Author : Kieran Bishop

#if UNITY_EDITOR

using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.Runtime.CompilerServices;
using Carethyl.Utils.Bindings;

namespace Carethyl.Utils.Editor
{
    public abstract class GetValueDrawer<T> : PropertyDrawer
    {
        /// <summary>
        /// Called when updating the GUI of a property drawer.
        /// </summary>
        /// <param name="_position">GUI rect.</param>
        /// <param name="_property">Property being edited.</param>
        /// <param name="_label">Content of property label.</param>
        public override void OnGUI(Rect _position, SerializedProperty _property, GUIContent _label)
        {
            // Begin property drawer
            EditorGUI.BeginProperty(_position, _label, _property);

            // Get property named 'TargetObject'
            SerializedProperty targetObjectProperty = _property.serializedObject.FindProperty("TargetObject");

            // Get the object being referenced
            UnityEngine.Object targetObject = targetObjectProperty != null ? targetObjectProperty.objectReferenceValue : null;

            // NRE check
            if (targetObject == null)
            {
                EditorGUI.PropertyField(_position, _property, _label);
                EditorGUI.EndProperty();
                return;
            }

            // Get all public / non-public float fields and properties
            Type type = targetObject.GetType();
            BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            
            // "None" as a default optoin
            List<string> valueMembers = new List<string>
            {
                "None"
            };

            // Iterate through all fields
            foreach (FieldInfo field in type.GetFields(flags))
            {
                // If field if its a float
                if (field.FieldType == typeof(T))
                {
                    // Skip compiler generated backing fields
                    if (field.GetCustomAttribute<CompilerGeneratedAttribute>() != null) continue;

                    // Add field
                    valueMembers.Add(field.Name);
                }
            }

            // Iterate through all properties
            foreach (PropertyInfo property in type.GetProperties(flags))
            {
                // Add property if its a float
                if (property.PropertyType == typeof(T) && property.CanRead)
                {
                    // Add property
                    valueMembers.Add(property.Name);
                }
            }

            // Reset index of selection
            int currentIndex = Mathf.Max(0, valueMembers.IndexOf(_property.stringValue));

            // Dropdown of all float values on this object and "None"
            int selectedIndex = EditorGUI.Popup(_position, _label.text, currentIndex, valueMembers.ToArray());

            // Set the value on the property
            _property.stringValue = (selectedIndex > 0) ? valueMembers[selectedIndex] : "";

            // Complete property drawer
            EditorGUI.EndProperty();
        }
    }

    [CustomPropertyDrawer(typeof(GetFloatAttribute))] public class GetFloatDrawer : GetValueDrawer<float> {}
    [CustomPropertyDrawer(typeof(GetIntAttribute))] public class GetIntDrawer : GetValueDrawer<int> {}
    [CustomPropertyDrawer(typeof(GetBoolAttribute))] public class GetBoolDrawer : GetValueDrawer<bool> {}
}

#endif