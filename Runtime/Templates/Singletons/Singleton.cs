// Description : Templated singleton class.
// Author : Kieran Bishop

using System;
using UnityEngine;

namespace Carethyl.Utils.Singletons
{
    /// <summary>
    /// Create a singleton 
    /// /// </summary>
    /// <typeparam name="T">Type of singleton to create</typeparam>
    public abstract class Singleton<T> where T : class, new()
    {
        static readonly Lazy<T> _instance = new Lazy<T>(() => CreateInstance());
        
        public static T Instance
        {
            // Getter
            get
            {
                // Return object
                return _instance.Value;
            }
        }

        static T CreateInstance()
        {
            return Activator.CreateInstance(typeof(T), true) as T;
        }

        /// <summary>
        /// Setup this object.
        /// </summary>
        public virtual void Initialise()
        {
            Debug.Log($"Created '{typeof(T).Name}'");
        }
    }
}