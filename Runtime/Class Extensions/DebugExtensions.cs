// Description : Extension methods to do with Debug drawing.
// Author : Kieran Bishop

using UnityEngine;

namespace Carethyl.Utils
{
    public static class DebugExtensions
    {
        /// <summary>
        /// Draw a representation of a sphere cast with Debug.DrawLine.
        /// </summary>
        /// <param name="_origin">Origin of sphere cast.</param>
        /// <param name="_radius">Radius of sphere cast.</param>
        /// <param name="_direction">Direction of sphere cast.</param>
        /// <param name="_distance">Distance of sphere cast./</param>
        /// <param name="_color">Color to draw.</param>
        /// <param name="_lifetime">Lifetime of drawn sphere cast.</param>
        public static void DrawSphereCast(Vector3 _origin, float _radius, Vector3 _direction, float _distance, Color _color, float _lifetime = 5.0f)
        {
            //float actualDistance = hit.collider != null ? hit.distance : distance;
            Vector3 endPoint = _origin + _direction.normalized * _distance;

            // Draw the "Spheres" at start and end using circles
            DrawWireSphere(_origin, _radius, _direction, _color, _lifetime);
            DrawWireSphere(endPoint, _radius, _direction, _color, _lifetime);

            // Calculate parameters for lines to connect spheres
            Vector3 up = Vector3.Cross(_direction, Vector3.forward).normalized * _radius;
            if (up == Vector3.zero) up = Vector3.up * _radius;
            Vector3 right = Vector3.Cross(_direction, up).normalized * _radius;

            // Draw the path lines
            Debug.DrawLine(_origin + up, endPoint + up, _color, _lifetime);
            Debug.DrawLine(_origin - up, endPoint - up, _color, _lifetime);
            Debug.DrawLine(_origin + right, endPoint + right, _color, _lifetime);
            Debug.DrawLine(_origin - right, endPoint - right, _color, _lifetime);
        }

        /// <summary>
        /// Draw a representation of a sphere with Debug.DrawLine.
        /// </summary>
        /// <param name="_center">Center of sphere.</param>
        /// <param name="_radius">Radius of sphere.</param>
        /// <param name="_direction">Direction of sphere.</param>
        /// <param name="_color">Color to draw.</param>
        /// <param name="_lifetime">Lifetime of drawn sphere.</param>
        public static void DrawWireSphere(Vector3 _center, float _radius, Vector3 _direction, Color _color, float _lifetime = 5.0f)
        {
            // Edge case for zero vector
            if (_direction == Vector3.zero) _direction = Vector3.up;

            // Create a rotation that aligns the 'up' axis of the sphere with our direction
            Quaternion rotation = Quaternion.LookRotation(_direction);
            
            // Create circle segments with draw lines
            float angleStep = 10.0f;
            for (float i = 0; i < 360; i += angleStep)
            {
                // Convert to radians
                float currentRad = Mathf.Deg2Rad * i;
                float nextRad = Mathf.Deg2Rad * (i + angleStep);

                // Define positoin of current point
                float currentSin = Mathf.Sin(currentRad) * _radius;
                float currentCos = Mathf.Cos(currentRad) * _radius;

                // Define position of next point
                float nextSin = Mathf.Sin(nextRad) * _radius;
                float nextCos = Mathf.Cos(nextRad) * _radius;

                // Define the three circles in local space
                Vector3[] ringPoints = new Vector3[]
                {
                    new Vector3(currentSin, currentCos, 0), new Vector3(nextSin, nextCos, 0), // Local XY
                    new Vector3(currentSin, 0, currentCos), new Vector3(nextSin, 0, nextCos), // Local XZ
                    new Vector3(0, currentSin, currentCos), new Vector3(0, nextSin, nextCos)  // Local YZ
                };

                // Rotate local points to align with the direction and draw
                for (int j = 0; j < ringPoints.Length; j += 2)
                {
                    Vector3 start = _center + (rotation * ringPoints[j]);
                    Vector3 end = _center + (rotation * ringPoints[j + 1]);
                    Debug.DrawLine(start, end, _color, _lifetime);
                }
            }
        }
    }
}