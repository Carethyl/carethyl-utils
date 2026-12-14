// Description : Adds a toggle in the inspector for each game object that controls the objects "active state"
// Author : Kieran Bishop

#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace Carethyl.Utils.Editor
{
    [InitializeOnLoad]
    public static class HierarchyActiveToggle
    {
        const float offsetFromIcon = -28.0f;
        const float toggleWidth = 16.0f;

        /// <summary>
        /// Default constructor
        /// </summary>
        static HierarchyActiveToggle()
        {
            EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyWindowItemOnGUI;
        }

        static void OnHierarchyWindowItemOnGUI(int _instanceID, Rect _selectionRect)
        {
            // Associated game object
            GameObject gameObject = EditorUtility.EntityIdToObject((EntityId)_instanceID) as GameObject;
            if (gameObject == null) return;

            // Rect for toggle
            Rect toggleRect = new Rect(_selectionRect.x + offsetFromIcon, _selectionRect.y, toggleWidth, _selectionRect.height);

            // Begin checking for GUI changes
            EditorGUI.BeginChangeCheck();

            // Create button
            bool isActive = EditorGUI.Toggle(toggleRect, gameObject.activeSelf);

            // Stop checking for GUI changes
            // And if a change was found
            if (EditorGUI.EndChangeCheck())
            {
                // Change active state of object and record change
                Undo.RecordObject(gameObject, "Toggle GameObject Active State");
                gameObject.SetActive(isActive);
            }
        }
    }
}

#endif
