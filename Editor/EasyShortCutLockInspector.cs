// Description: Make "Control + L" a key to toggle locking the currently selected inspector
// Author: https://github.com/SolidAlloy/EasyShortcutLockInspector/tree/main

#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
 
namespace Carethyl.Utils.Editor
{
    internal class EasyShortCutLockInspector : MonoBehaviour
    {
        [MenuItem("Edit/Toggle Inspector Lock %l")]
        public static void Lock()
        {
            ActiveEditorTracker.sharedTracker.isLocked = ! ActiveEditorTracker.sharedTracker.isLocked;
            ActiveEditorTracker.sharedTracker.ForceRebuild ();
        }

        [MenuItem("Edit/Toggle Inspector Lock %l", true)]
        public static bool Valid()
        {
            return ActiveEditorTracker.sharedTracker.activeEditors.Length != 0;
        }
    }
}

#endif