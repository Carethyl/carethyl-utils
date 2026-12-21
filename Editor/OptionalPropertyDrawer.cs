// Description : Editor script for Optional<>
// Author : aarthificial - https://www.youtube.com/watch?v=uZmWgQ7cLNI

#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;

namespace Carethyl.Utils.Editor
{
    [CustomPropertyDrawer(typeof(Optional<>))]
    public class OptionalPropertyDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty _property, GUIContent _label)
        {
            SerializedProperty valueProperty = _property.FindPropertyRelative("value");
            return EditorGUI.GetPropertyHeight(valueProperty, _label);
        }

        public override void OnGUI(Rect _position, SerializedProperty _property, GUIContent _label)
        {
            // Cache value and state of optional
            SerializedProperty valueProperty = _property.FindPropertyRelative("value");
            SerializedProperty enabledProperty = _property.FindPropertyRelative("enabled");

            // Decrease width by width of checkbox
            _position.width -= 24;

            // Draw value property
            EditorGUI.BeginDisabledGroup(!enabledProperty.boolValue);
            EditorGUI.PropertyField(_position, valueProperty, _label, true);
            EditorGUI.EndDisabledGroup();

            // Draw enabled property
            _position.x += _position.width + 24;
            _position.width = _position.height = EditorGUI.GetPropertyHeight(enabledProperty);
            _position.x -= _position.width;
            EditorGUI.PropertyField(_position, enabledProperty, GUIContent.none);
        }
    }
}

#endif