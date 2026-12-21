using UnityEngine;

namespace Game.Utils
{
    /// <summary>
    /// Набор статических вспомогательных методов для отрисовки плоских, объёмных примитивов и стрелок в Gizmos.
    /// </summary>
    public static class GizmoShapes
    {
        private const int DefaultCircleSegments = 32;

        /// <summary>
        /// Отрисовывает сферу в заданной точке.
        /// </summary>
        public static void DrawSphere(Vector3 center, float radius, Color color)
        {
            Gizmos.color = color;
            Gizmos.DrawSphere(center, radius);
        }

        /// <summary>
        /// Отрисовывает плоскую окружность в горизонтальной плоскости XZ.
        /// </summary>
        public static void DrawCircle(Vector3 center, float radius, Color color)
        {
            Gizmos.color = color;
            DrawCircleXZ(center, radius);
        }

        /// <summary>
        /// Отрисовывает плоский прямоугольник в горизонтальной плоскости XZ с учётом поворота.
        /// </summary>
        public static void DrawWireRect(Vector3 center, Quaternion rotation, Vector2 size, Color color)
        {
            Gizmos.color = color;
            DrawRectXZ(center, rotation, size);
        }

        /// <summary>
        /// Отрисовывает проволочную сферу в заданной точке.
        /// </summary>
        public static void DrawWireSphere(Vector3 center, float radius, Color color)
        {
            Gizmos.color = color;
            Gizmos.DrawWireSphere(center, radius);
        }

        /// <summary>
        /// Отрисовывает проволочный цилиндр, стоящий основанием на точке <paramref name="baseCenter"/>.
        /// </summary>
        public static void DrawWireCylinder(Vector3 baseCenter, float radius, float height, Color color)
        {
            Gizmos.color = color;

            Vector3 topCenter = baseCenter + Vector3.up * height;
            DrawCircleXZ(baseCenter, radius);
            DrawCircleXZ(topCenter, radius);

            Gizmos.DrawLine(baseCenter + Vector3.forward * radius, topCenter + Vector3.forward * radius);
            Gizmos.DrawLine(baseCenter - Vector3.forward * radius, topCenter - Vector3.forward * radius);
            Gizmos.DrawLine(baseCenter + Vector3.right * radius, topCenter + Vector3.right * radius);
            Gizmos.DrawLine(baseCenter - Vector3.right * radius, topCenter - Vector3.right * radius);
        }

        /// <summary>
        /// Отрисовывает проволочный параллелепипед по горизонтальным размерам <paramref name="areaSize"/> и высоте <paramref name="height"/>.
        /// </summary>
        public static void DrawWireBox(Vector3 baseCenter, Quaternion rotation, Vector2 areaSize, float height, Color color)
        {
            Gizmos.color = color;

            Vector3 topCenter = baseCenter + Vector3.up * height;
            DrawRectXZ(baseCenter, rotation, areaSize);
            DrawRectXZ(topCenter, rotation, areaSize);

            float halfX = areaSize.x * 0.5f;
            float halfZ = areaSize.y * 0.5f;

            Vector3 c0 = rotation * new Vector3(-halfX, 0f, -halfZ);
            Vector3 c1 = rotation * new Vector3(-halfX, 0f, halfZ);
            Vector3 c2 = rotation * new Vector3(halfX, 0f, halfZ);
            Vector3 c3 = rotation * new Vector3(halfX, 0f, -halfZ);

            Gizmos.DrawLine(baseCenter + c0, topCenter + c0);
            Gizmos.DrawLine(baseCenter + c1, topCenter + c1);
            Gizmos.DrawLine(baseCenter + c2, topCenter + c2);
            Gizmos.DrawLine(baseCenter + c3, topCenter + c3);
        }

        /// <summary>
        /// Отрисовывает направленную стрелку от точки <paramref name="origin"/> вдоль вектора <paramref name="direction"/>.
        /// </summary>
        public static void DrawArrow(Vector3 origin, Vector3 direction, float length, Color color, float headSize = 0.25f)
        {
            if (direction.sqrMagnitude < 0.0001f || length <= 0f)
                return;

            Gizmos.color = color;

            Vector3 dir = direction.normalized;
            Vector3 tip = origin + dir * length;
            Gizmos.DrawLine(origin, tip);

            Vector3 upAxis = Mathf.Abs(Vector3.Dot(dir, Vector3.up)) > 0.99f ? Vector3.forward : Vector3.up;
            Vector3 sideA = Vector3.Cross(dir, upAxis).normalized;
            Vector3 sideB = Vector3.Cross(dir, sideA).normalized;

            Vector3 backStep = -dir * headSize;
            float wing = headSize * 0.7f;

            Gizmos.DrawLine(tip, tip + backStep + sideA * wing);
            Gizmos.DrawLine(tip, tip + backStep - sideA * wing);
            Gizmos.DrawLine(tip, tip + backStep + sideB * wing);
            Gizmos.DrawLine(tip, tip + backStep - sideB * wing);
        }

        private static void DrawCircleXZ(Vector3 center, float radius)
        {
            float step = Mathf.PI * 2f / DefaultCircleSegments;

            for (int i = 0; i < DefaultCircleSegments; i++)
            {
                float angleA = i * step;
                float angleB = (i + 1) * step;

                Vector3 offsetA = new Vector3(Mathf.Cos(angleA) * radius, 0f, Mathf.Sin(angleA) * radius);
                Vector3 offsetB = new Vector3(Mathf.Cos(angleB) * radius, 0f, Mathf.Sin(angleB) * radius);

                Gizmos.DrawLine(center + offsetA, center + offsetB);
            }
        }

        private static void DrawRectXZ(Vector3 center, Quaternion rotation, Vector2 size)
        {
            float halfX = size.x * 0.5f;
            float halfZ = size.y * 0.5f;

            Vector3 p0 = center + rotation * new Vector3(-halfX, 0f, -halfZ);
            Vector3 p1 = center + rotation * new Vector3(-halfX, 0f, halfZ);
            Vector3 p2 = center + rotation * new Vector3(halfX, 0f, halfZ);
            Vector3 p3 = center + rotation * new Vector3(halfX, 0f, -halfZ);

            Gizmos.DrawLine(p0, p1);
            Gizmos.DrawLine(p1, p2);
            Gizmos.DrawLine(p2, p3);
            Gizmos.DrawLine(p3, p0);
        }
    }
}
