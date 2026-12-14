// Description: Adds a toolbar button that allows for quick scene changes.
// Author: Game Dev Guide - https://youtu.be/XFIkkDDFHfs?si=tr-u1D2F6psqpnS5

#if UNITY_EDITOR

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.SceneManagement;
using UnityEditor.Toolbars;
using UnityEngine;

namespace Carethyl.Utils.Editor
{
    public class EditorToolbarSceneButton : MonoBehaviour
    {
        // Toolbar button
        [MainToolbarElement("Scene Button", defaultDockPosition = MainToolbarDockPosition.Right)]
        public static MainToolbarElement GetSceneButton()
        {
            // Set icon as unity scene icon
            Texture2D assetIcon = EditorGUIUtility.IconContent("SceneAsset Icon").image as Texture2D;

            // Create toolbar button with icon
            MainToolbarButton toolbarButton = new MainToolbarButton(new MainToolbarContent("Scenes", assetIcon, "Open the scene selection tool"), OpenSearchableMenu);

            // Return object
            return toolbarButton;
        }

        static void OpenSearchableMenu()
        {
            SearchWindow.Open(new SearchWindowContext(GUIUtility.GUIToScreenPoint(Event.current.mousePosition)), ScriptableObject.CreateInstance<SceneSearchableMenu>());
        }
    }

    public class SceneSearchableMenu : ScriptableObject, ISearchWindowProvider
    {
        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext _context)
        {
            // Create tree
            List<SearchTreeEntry> tree = new List<SearchTreeEntry>();

            // Scene asset group
            SearchTreeGroupEntry group = new SearchTreeGroupEntry(new GUIContent("Scenes"), 0);
            tree.Add(group);

            // Add "Scenes" section to tree
            //SearchTreeGroupEntry scenes = new SearchTreeGroupEntry(new GUIContent("Scenes"), 1);
            //tree.Add(scenes);

            // Find all scenes in project
            string[] guids = AssetDatabase.FindAssets("t:SceneAsset");
            foreach (string guid in guids)
            {
                // Cache asset information
                string path = AssetDatabase.GUIDToAssetPath(guid);
                SceneAsset asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);

                // Create entry for scene
                SearchTreeEntry entry = new SearchTreeEntry(new GUIContent(asset.name))
                {
                    level = 1,
                    userData = asset
                };

                // Add entry
                tree.Add(entry);
            }

            // Return completed tree
            return tree;
        }

        public bool OnSelectEntry(SearchTreeEntry _searchTreeEntry, SearchWindowContext _context)
        {
            // Prompt user to save scene if required
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                // Open individual scene
                if (_searchTreeEntry.userData is SceneAsset asset)
                {
                    EditorSceneManager.OpenScene(AssetDatabase.GetAssetPath(asset));
                    return true;
                }
            }

            // Do nothing
            return false;
        }
    }
}

#endif