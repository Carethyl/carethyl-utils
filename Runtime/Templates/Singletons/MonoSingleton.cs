// Description : Templated singleton class that derives from MonoBehaviour.
// Author : Kieran Bishop

using UnityEngine;

namespace Carethyl.Utils.Singletons
{
    /// <summary>
    /// Create a singleton with base of a MonoBehaviour
    /// </summary>
    /// <typeparam name="T">Type of singleton to create</typeparam>
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        protected static T instance;
        public static bool HasInstance => instance != null;
        public static T TryGetInstance() => HasInstance ? instance : null;
        
        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindAnyObjectByType<T>();

                    if (instance == null)
                    {
                        GameObject newGameObject = new GameObject(typeof(T).Name + " Auto-Generated");
                        instance = newGameObject.AddComponent<T>();
                    }
                }

                return instance;
            }
        }

        /// <summary>
        /// Call base.Awake() in override if required.
        /// </summary>
        protected virtual void Awake()
        {
            Initialise();
        }

        /// <summary>
        /// Setup this object.
        /// </summary>
        protected virtual void Initialise()
        {
            if (!Application.isPlaying) return;

            instance = this as T;

            Debug.Log($"Created '{typeof(T).Name}'");
        }
    }
}
