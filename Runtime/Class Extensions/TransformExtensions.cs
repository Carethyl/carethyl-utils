// Description : Extension methods to do with Transforms.
// Author : Kieran Bishop

using UnityEngine;

namespace Carethyl.Utils
{
    public static class TransformExtensions
    {
        /// <summary>
        /// Have a transform copy another transform's position and rotation.
        /// </summary>
        /// <param name="_transform">Transform being affected.</param>
        /// <param name="_transformToSnapTo">Transfrom to snap to.</param>
        public static void SnapPositionAndRotationToOtherTransform(this Transform _transform, Transform _transformToSnapTo)
        {
            _transform.position = _transformToSnapTo.position;
            _transform.rotation = _transformToSnapTo.rotation;
        }
    }
}
