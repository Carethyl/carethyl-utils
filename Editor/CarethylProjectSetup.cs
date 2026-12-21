// Description: Project setup script from git-amend - https://www.youtube.com/watch?v=0_ZRHT2faQw
// Author: Carethyl

#if UNITY_EDITOR

using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

using static System.IO.Path;
using static UnityEditor.AssetDatabase;

namespace Carethyl.Utils
{    
    public static class ProjectSetup
    {
        [MenuItem("Tools/Carethyl/Setup/Import Essential Assets")]
        public static void ImportEssentials()
        {
            /*
            Essential assets
             - Odin Inspecotr
             - Better Hierarchy
             - Selection History
             - PrimeTween Free version
            */
            Assets.ImportAsset("Odin Inspector and Serializer.unitypackage", "Sirenix/Editor ExtensionsSystem");
            Assets.ImportAsset("Better Hierarchy.unitypackage", "Toaster Head/Editor ExtensionsUtilities");
            Assets.ImportAsset("Selection History.unitypackage", "Staggart Creations/Editor ExtensionsUtilities");
            Assets.ImportAsset("PrimeTween High-Performance Animations and Sequences.unitypackage", "Kyrylo Kuzyk/Editor ExtensionsAnimation");
        }

        [MenuItem("Tools/Carethyl/Setup/Install Essential Packages")]
        public static void InstallPackages()
        {
            Packages.InstallPackages(new string[]
            {
                "com.unity.2d.sprite",
                "com.unity.cinemachine",
                "com.unity.probuilder",
                "com.unity.ide.rider",
                "com.unity.nuget.newtonsoft-json",
                "com.unity.inputsystem" // New input system requires restart, import last
            });
        }

        [MenuItem("Tools/Carethyl/Setup/Create Folders")]
        public static void CreateFolders()
        {
            // Create new folder directories
            Folders.Create(
                "_Project",
                "01 Scripts",
                "01 Scripts/Editor",
                "01 Scripts/Tests",
                "01 Scripts/Tests/Editor",
                "01 Scripts/Tests/Runtime",
                "02 Prefabs",
                "02 Prefabs/UI",
                // Folder is move and renamed to "03 Scenes" later
                "04 Textures",
                "05 Materials",
                "05 Materials/UI",
                "06 Meshes",
                "07 Audio",
                "08 Data",
                "09 Shaders",
                "10 Settings"
            );
            Folders.Create("Resources");
            Refresh();

            // Move existing directories
            Folders.Move("_Project", "Scenes");
            Folders.Move("_Project/10 Settings", "Settings");
            Refresh();

            // Create new directories based on moved directories
            Folders.Rename("_Project/Scenes", "03 Scenes");
            Folders.Rename("_Project/10 Settings/Settings", "Rendering");

            // Delete unused directories
            Folders.Delete("TutorialInfo");
            Refresh();
            
            // Move input actions to settings
            MoveAsset("Assets/InputSystem_Actions.inputactions", "Assets/_Project/10 Settings/InputSystem_Actions.inputactions");

            // Delete Readme.asset
            DeleteAsset("Assets/Readme.asset");
            Refresh();
        }

        static class Assets
        {
            public static void ImportAsset(string _assetName, string _folder)
            {
                // C:/Users/<username>/AppData/Roaming
                string basePath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
                
                // C:/Users/<username>/AppData/Roaming/Unity/Asset Store-5.x
                string assetsFolder = Combine(basePath, "Unity/Asset Store-5.x");

                // Import package
                ImportPackage(Combine(assetsFolder, _folder, _assetName), false);
            }
        }

        static class Packages
        {
            static AddRequest request;
            static Queue<string> packagesToInstall = new Queue<string>();

            static async void StartNextPackageInstallation()
            {
                // Make request to package installer
                request = Client.Add(packagesToInstall.Dequeue());

                // Await completion
                while (!request.IsCompleted) await Task.Delay(10);

                // Debug if package was installed
                if (request.Status == StatusCode.Success) Debug.Log("Installed: " + request.Result.packageId);
                else if (request.Status >= StatusCode.Failure) Debug.LogError(request.Error.message);

                // If more packages need to be installed
                if (packagesToInstall.Count > 0)
                {
                    // Delay 1 second for files to update
                    await Task.Delay(1000);

                    // Install another package
                    StartNextPackageInstallation();
                }
            }

            public static void InstallPackages(string[] _packages)
            {
                // Create queue of packages
                foreach (string package in _packages) packagesToInstall.Enqueue(package);
                
                // Start queue installation of packages
                if (packagesToInstall.Count > 0) StartNextPackageInstallation();
            }
        }

        static class Folders
        {
            public static void Rename(string _oldFolderName, string _newName)
            {
                RenameAsset($"Assets/{_oldFolderName}", _newName);
            }

            public static void Delete(string _folderName)
            {
                string pathToDelete = $"Assets/{_folderName}";

                if (IsValidFolder(pathToDelete)) DeleteAsset(pathToDelete);
            }

            public static void Move(string _newParent, string _folderName)
            {
                string sourcePath = $"Assets/{_folderName}";

                if (IsValidFolder(sourcePath))
                {
                    string destinationPath = $"Assets/{_newParent}/{_folderName}";
                    string error = MoveAsset(sourcePath, destinationPath);

                    if (!string.IsNullOrEmpty(error))
                    {
                        Debug.LogError($"Failed to move {_folderName}: {error}");
                    }
                }
            }

            static void CreateSubFolders(string _rootPath, string _folderHierarchy)
            {
                string[] folders = _folderHierarchy.Split('/');
                string currentPath = _rootPath;

                foreach (string folder in folders)
                {
                    currentPath = Combine(currentPath, folder);
                    if (!Directory.Exists(currentPath)) Directory.CreateDirectory(currentPath);
                }
            }

            public static void Create(string _root, params string[] _folders)
            {
                string fullPath = Combine(Application.dataPath, _root);

                if (!Directory.Exists(fullPath)) Directory.CreateDirectory(fullPath);

                foreach (string folder in _folders)
                {
                    CreateSubFolders(fullPath, folder);
                }
            }
        }
    }
}

#endif