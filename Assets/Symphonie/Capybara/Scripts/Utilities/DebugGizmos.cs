using UnityEditor;
using UnityEngine;

namespace Symphonie.Capybara {
    public static class DebugGizmos {

        static Vector3[] _CubeVerts = new Vector3[8];
        public static void DrawBounds(Matrix4x4 pmat, Bounds bounds, Color color, float duration = 0) {
            for(int i = 0; i < 8; i++) {
                Vector3 extents = bounds.extents;
                extents.Scale(new Vector3((i & 1) == 0 ? 1 : -1, ((i>>1) & 1) == 0 ? 1 : -1, ((i>>2) & 1) == 0 ? 1 : -1));
                _CubeVerts[i] = pmat.MultiplyPoint(bounds.center + extents);
            }
            Debug.DrawLine(_CubeVerts[0], _CubeVerts[1], color, duration);
            Debug.DrawLine(_CubeVerts[1], _CubeVerts[3], color, duration);
            Debug.DrawLine(_CubeVerts[3], _CubeVerts[2], color, duration);
            Debug.DrawLine(_CubeVerts[2], _CubeVerts[0], color, duration);
            Debug.DrawLine(_CubeVerts[4], _CubeVerts[5], color, duration);
            Debug.DrawLine(_CubeVerts[5], _CubeVerts[7], color, duration);
            Debug.DrawLine(_CubeVerts[7], _CubeVerts[6], color, duration);
            Debug.DrawLine(_CubeVerts[6], _CubeVerts[4], color, duration);
            Debug.DrawLine(_CubeVerts[0], _CubeVerts[4], color, duration);
            Debug.DrawLine(_CubeVerts[1], _CubeVerts[5], color, duration);
            Debug.DrawLine(_CubeVerts[2], _CubeVerts[6], color, duration);
            Debug.DrawLine(_CubeVerts[3], _CubeVerts[7], color, duration);
        }
    }
}

