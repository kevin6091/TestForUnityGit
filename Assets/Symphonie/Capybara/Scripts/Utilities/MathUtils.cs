using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Symphonie.Capybara {
    public static class MathUtils {
        public static Vector3 VecToYawPitchMag(Vector3 vec) {
            float yaw = Mathf.Atan2(vec.x, vec.z) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(vec.y / vec.magnitude) * Mathf.Rad2Deg;
            float mag = vec.magnitude;
            return new Vector3(yaw, pitch, mag);
        }

        public static Vector3 YawPitchMagToVec(Vector3 yawPitchMag) {
            float yaw = yawPitchMag.x * Mathf.Deg2Rad;
            float pitch = yawPitchMag.y * Mathf.Deg2Rad;
            float mag = yawPitchMag.z;
            float cosPitch = Mathf.Cos(pitch);
            return new Vector3(mag * cosPitch * Mathf.Cos(yaw), mag * Mathf.Sin(pitch), mag * cosPitch * Mathf.Sin(yaw));
        }

        /// <summary>
        /// Smooth damp an Vector3 consist of yaw, pitch, and magnitude.
        /// </summary>
        /// <remarks>
        /// Yaw and pitch are in degrees.
        /// </remarks>
        public static Vector3 SmoothDampYawPitchMag(Vector3 currentYawPitchMag, Vector3 targetYawPitchMag, ref Vector3 currentVelocity, 
            float smoothTime, float maxRotationSpeed, float maxMagnitudeSpeed, float deltaTime) 
        {
            float yaw = Mathf.SmoothDampAngle(currentYawPitchMag.x, targetYawPitchMag.x, ref currentVelocity.x, smoothTime, maxRotationSpeed, deltaTime);
            float pitch = Mathf.SmoothDampAngle(currentYawPitchMag.y, targetYawPitchMag.y, ref currentVelocity.y, smoothTime, maxRotationSpeed, deltaTime);
            float mag = Mathf.SmoothDamp(currentYawPitchMag.z, targetYawPitchMag.z, ref currentVelocity.z, smoothTime, maxMagnitudeSpeed, deltaTime);

            return new Vector3(yaw, pitch, mag);
        }

        /// <summary>
        /// Smooth damp an Vector3 consist of yaw, pitch, and magnitude.
        /// </summary>
        /// <remarks>
        /// Yaw and pitch are in degrees.
        /// </remarks>
        public static Vector3 SmoothDampYawPitchMag(Vector3 currentYawPitchMag, Vector3 targetYawPitchMag, ref Vector3 currentVelocity, 
            float smoothTime, float maxRotationSpeed, float maxMagnitudeSpeed) 
            => SmoothDampYawPitchMag(currentYawPitchMag, targetYawPitchMag, ref currentVelocity, smoothTime, maxRotationSpeed, maxMagnitudeSpeed, Time.deltaTime);


        /// <summary>
        /// Smooth damp an Vector3 consist of yaw, pitch, and magnitude.
        /// </summary>
        /// <remarks>
        /// Yaw and pitch are in degrees.
        /// </remarks>
        public static Vector3 SmoothDampYawPitchMag(Vector3 currentYawPitchMag, Vector3 targetYawPitchMag, ref Vector3 currentVelocity, float smoothTime)
            => SmoothDampYawPitchMag(currentYawPitchMag, targetYawPitchMag, ref currentVelocity, smoothTime, Mathf.Infinity, Mathf.Infinity, Time.deltaTime);




        /// <summary>
        /// Smooth damp an Vector3 by converting it to yaw, pitch, and magnitude, and then back to vector.
        /// </summary>
        public static Vector3 SmoothDampThroughYawPitchMag(Vector3 current, Vector3 target, ref Vector3 currentVelocityYawPitchMag, 
            float smoothTime, float maxRotationSpeed, float maxMagnitudeSpeed, float deltaTime) 
        {
            target = VecToYawPitchMag(target);
            current = VecToYawPitchMag(current);
            Vector3 result = SmoothDampYawPitchMag(current, target, ref currentVelocityYawPitchMag, smoothTime, maxRotationSpeed, maxMagnitudeSpeed);
            return YawPitchMagToVec(result);
        }

        /// <summary>
        /// Smooth damp an Vector3 by converting it to yaw, pitch, and magnitude, and then back to vector.
        /// </summary>
        public static Vector3 SmoothDampThroughYawPitchMag(Vector3 current, Vector3 target, ref Vector3 currentVelocityYawPitchMag, 
            float smoothTime, float maxRotationSpeed, float maxMagnitudeSpeed)
            => SmoothDampThroughYawPitchMag(current, target, ref currentVelocityYawPitchMag, smoothTime, maxRotationSpeed, maxMagnitudeSpeed, Time.deltaTime);

        /// <summary>
        /// Smooth damp an Vector3 by converting it to yaw, pitch, and magnitude, and then back to vector.
        /// </summary>
        public static Vector3 SmoothDampThroughYawPitchMag(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime)
            => SmoothDampThroughYawPitchMag(current, target, ref currentVelocity, smoothTime, Mathf.Infinity, Mathf.Infinity, Time.deltaTime);


        
        public static Matrix4x4 AddByComponent(Matrix4x4 x, Matrix4x4 y) {
            Matrix4x4 result = Matrix4x4.zero;
            result.SetColumn(0, x.GetColumn(0) + y.GetColumn(0));
            result.SetColumn(1, x.GetColumn(1) + y.GetColumn(1));
            result.SetColumn(2, x.GetColumn(2) + y.GetColumn(2));
            result.SetColumn(3, x.GetColumn(3) + y.GetColumn(3));
            return result;
        }



        /// <summary>
        /// Finds the nearest point on a triangle to a given point in 3D space.
        /// </summary>
        /// <param name="point">The point to find the nearest triangle point from</param>
        /// <param name="a">First vertex of the triangle</param>
        /// <param name="b">Second vertex of the triangle</param>
        /// <param name="c">Third vertex of the triangle</param>
        /// <returns>A tuple containing the nearest point and its barycentric coordinates</returns>
        public static (Vector3 nearestPoint, Vector3 barycentricCoords) NearestPointOnTriangle(Vector3 point, Vector3 a, Vector3 b, Vector3 c)
        {
            // Compute vectors
            Vector3 ab = b - a;
            Vector3 ac = c - a;
            Vector3 ap = point - a;

            // Compute dot products
            float d1 = Vector3.Dot(ab, ap);
            float d2 = Vector3.Dot(ac, ap);
            float d3 = Vector3.Dot(ab, ab);
            float d4 = Vector3.Dot(ac, ac);
            float d5 = Vector3.Dot(ab, ac);

            // Compute barycentric coordinates
            float denom = d3 * d4 - d5 * d5;
            float u = (d4 * d1 - d5 * d2) / denom;
            float v = (d3 * d2 - d5 * d1) / denom;

            // Clamp barycentric coordinates
            u = Mathf.Clamp01(u);
            v = Mathf.Clamp01(v);
            
            // Ensure u + v <= 1
            if (u + v > 1f)
            {
                u = 1f - v;
            }

            // Compute the nearest point
            Vector3 nearestPoint = a + u * ab + v * ac;

            // Return the nearest point and its barycentric coordinates
            return (nearestPoint, new Vector3(1f - u - v, u, v));
        }


        /// <summary>
        /// Finds the nearest point on a triangle mesh to a given point in 3D space.
        /// </summary>
        /// <param name="point">The point to find the nearest triangle point from</param>
        /// <param name="triangles">An enumerable collection of triangles, where each triangle is represented by three vertices</param>
        /// <returns>A tuple containing the nearest point on the mesh, the triangle it belongs to, and its barycentric coordinates</returns>
        public static (float distance, Vector3 nearestPoint, Vector3 barycentricCoords, int triangleIndex) NearestPointOnTriangleMesh(
            Vector3 point, 
            IList<(int v0, int v1, int v2)> triIndices,
            IList<Vector3> vertices)
        {
            // Validate input
            if (triIndices == null || triIndices.Count == 0)            
                throw new System.ArgumentException("Triangle indices cannot be null or empty", nameof(triIndices));
            if (vertices == null || vertices.Count == 0)            
                throw new System.ArgumentException("Vertices cannot be null or empty", nameof(vertices));
            

            // Initialize variables to track the nearest point
            Vector3 nearestPointOverall = Vector3.zero;
            int nearestTriangleIndex = -1;
            Vector3 nearestBarycentricCoords = Vector3.zero;
            float minDistanceSqr = float.MaxValue;

            // Iterate through all triangles to find the nearest point
            for (int i = 0; i < triIndices.Count; i++) {
                // Unpack triangle vertices
                var a = vertices[triIndices[i].v0];
                var b = vertices[triIndices[i].v1];
                var c = vertices[triIndices[i].v2];

                // Find nearest point on this specific triangle
                var (nearestPointOnTriangle, barycentricCoords) = NearestPointOnTriangle(point, a, b, c);

                // Calculate squared distance
                float distanceSqr = Vector3.SqrMagnitude(nearestPointOnTriangle - point);

                // Update if this is the closest point found so far
                if (distanceSqr < minDistanceSqr) {
                    minDistanceSqr = distanceSqr;
                    nearestPointOverall = nearestPointOnTriangle;
                    nearestTriangleIndex = i;
                    nearestBarycentricCoords = barycentricCoords;
                }
            }

            return (Mathf.Sqrt(minDistanceSqr), nearestPointOverall, nearestBarycentricCoords, nearestTriangleIndex);
        }

    }

    public static class MathExtensions {
        public static Vector3 ToRotVec(this Quaternion rotation) {
            Vector3 axis;
            float angle;
            rotation.ToAngleAxis(out angle, out axis);
            return axis * angle * Mathf.Deg2Rad;
        }


        public static Quaternion RotVecToQuat(this Vector3 rotVec) {
            return Quaternion.AngleAxis(rotVec.magnitude * Mathf.Rad2Deg, rotVec.normalized);
        }


        public static Matrix4x4 ComponentScaled(this Matrix4x4 matrix, float scale) {
            matrix.SetColumn(0, matrix.GetColumn(0) * scale);
            matrix.SetColumn(1, matrix.GetColumn(1) * scale);
            matrix.SetColumn(2, matrix.GetColumn(2) * scale);
            matrix.SetColumn(3, matrix.GetColumn(3) * scale);
            return matrix;
        }

        public static Vector3 GetMultiplied(this Vector3 vec, Vector3 scale) {
            return new Vector3(vec.x * scale.x, vec.y * scale.y, vec.z * scale.z);
        }
        public static Vector3 GetDivided(this Vector3 vec, Vector3 scale) {
            return new Vector3(vec.x / scale.x, vec.y / scale.y, vec.z / scale.z);
        }

        
    }
}