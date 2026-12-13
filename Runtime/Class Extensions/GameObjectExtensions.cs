// Description : Extension methods to do with GameObjects.
// Author : Kieran Bishop

using UnityEngine;

namespace Carethyl.Utils
{
    public static class GameObjectExtensions
    {
        /// <summary>
        /// Sets the layer of this GameObject and its children recursively.
        /// </summary>
        public static void SetLayerRecursively(this GameObject _gameObject, int _layer)
        {
            // NRE
            if (_gameObject == null) return;

            // Assign layer of root object
            _gameObject.layer = _layer;

            // Set layers of children
            foreach (Transform child in _gameObject.transform)
            {
                // NRE
                if (child != null)
                {
                    child.gameObject.SetLayerRecursively(_layer);
                }
            }
        }

        /// <summary>
        /// Sets the layer of this GameObject and its children recursively.
        /// </summary>
        public static void SetLayerRecursively(this GameObject _gameObject, string _layer)
        {
            // Layer
            int layerIndex = LayerMask.NameToLayer(_layer);
            
            // Validate layer exists
            if (layerIndex != -1)
            {
                // Set layers
                _gameObject.SetLayerRecursively(layerIndex);
            }

            // Layer does not exist
            else
            {
                Debug.LogError($"Layer '{_layer}' does not exist!");
            }
        }
    }
}