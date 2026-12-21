using Game.Utils;
using UnityEngine;

namespace Game.Spawning
{
    /// <summary>
    /// Stateless-сервис расчёта безопасных точек спавна с проверкой пола, стен и занятости пространства.
    /// </summary>
    public class SpawnPointResolver : ISpawnPointResolver
    {
        private const int MaxSpawnAttempts = 16;
        private const float FlatRayTopPadding = 0.25f;
        private const float WallCheckHeightOffset = 0.8f;

        /// <inheritdoc />
        public bool TryResolvePoint(Transform origin, PointSpawnSettings settings, out Vector3 position, out Quaternion rotation)
        {
            if (origin == null)
            {
                position = Vector3.zero;
                rotation = Quaternion.identity;
                return false;
            }

            rotation = ResolveRotation(origin, SpawnRotationMode.SpawnerForward);
            position = origin.position;

            return settings == null || TryValidatePoint(origin.position, position, settings, checkWalls: false, out position);
        }

        /// <inheritdoc />
        public bool TryResolvePose(Transform origin, SpawnAreaSettings settings, out Vector3 position, out Quaternion rotation)
        {
            if (origin == null || settings == null)
            {
                position = origin != null ? origin.position : Vector3.zero;
                rotation = origin != null ? origin.rotation : Quaternion.identity;
                return false;
            }

            rotation = ResolveRotation(origin, settings.RotationMode);

            if (settings.Shape == SpawnAreaShape.Point)
            {
                return TryValidatePoint(origin.position, origin.position, settings, checkWalls: false, out position);
            }

            for (int attempt = 0; attempt < MaxSpawnAttempts; attempt++)
            {
                Vector3 localOffset = GenerateLocalOffset(settings);
                Vector3 worldCandidate = origin.TransformPoint(localOffset);

                if (TryValidatePoint(origin.position, worldCandidate, settings, checkWalls: true, out position))
                    return true;
            }

            position = origin.position;
            return false;
        }

        /// <summary>
        /// Отрисовывает в окне Scene точку спавна и (опционально) стрелку направления взгляда.
        /// </summary>
        public static void DrawPointGizmos(Transform origin, bool showDirectionArrow, Color gizmoColor)
        {
            if (origin == null)
                return;

            Vector3 center = origin.position;
            GizmoShapes.DrawSphere(center, 0.2f, gizmoColor);

            if (showDirectionArrow)
            {
                Vector3 flatForward = origin.forward;
                flatForward.y = 0f;
                if (flatForward.sqrMagnitude < 0.001f)
                    flatForward = Vector3.forward;

                GizmoShapes.DrawArrow(center, flatForward, 1.2f, gizmoColor);
            }
        }

        /// <summary>
        /// Отрисовывает в окне Scene точечный спавнер со стрелкой направления, глубиной пола и подсветкой пересечений.
        /// </summary>
        public static void DrawValidatedPointGizmos(Transform origin, PointSpawnSettings settings, Color gizmoColor)
        {
            if (origin == null)
                return;

            DrawPointGizmos(origin, true, gizmoColor);

            if (settings != null)
            {
                DrawPointValidationGizmos(origin.position, settings, gizmoColor, drawDepthArrow: true);
            }
        }

        /// <summary>
        /// Отрисовывает в окне Scene точку спавна, стрелку направления, плоскую или объёмную область
        /// и стрелку глубины поиска поверхности (для плоских форм).
        /// </summary>
        public static void DrawAreaGizmos(Transform origin, SpawnAreaSettings settings, Color gizmoColor)
        {
            if (origin == null)
                return;

            bool showArrow = settings == null || settings.RotationMode != SpawnRotationMode.RandomY;
            DrawPointGizmos(origin, showArrow, gizmoColor);

            if (settings == null)
                return;

            Vector3 center = origin.position;

            switch (settings.Shape)
            {
                case SpawnAreaShape.Point:
                    DrawPointValidationGizmos(center, settings, gizmoColor, drawDepthArrow: true);
                    return;

                case SpawnAreaShape.Circle:
                    GizmoShapes.DrawCircle(center, settings.Radius, gizmoColor);
                    break;

                case SpawnAreaShape.Rect:
                    GizmoShapes.DrawWireRect(center, origin.rotation, settings.AreaSize, gizmoColor);
                    break;

                case SpawnAreaShape.Cylinder:
                    GizmoShapes.DrawWireCylinder(center, settings.Radius, settings.Height, gizmoColor);
                    break;

                case SpawnAreaShape.Box:
                    GizmoShapes.DrawWireBox(center, origin.rotation, settings.AreaSize, settings.Height, gizmoColor);
                    break;
            }

            if (settings.SnapToGround && !settings.IsVolumetric)
            {
                DrawDepthArrow(center, settings.GroundCheckDepth, gizmoColor);
            }
        }

        private static void DrawPointValidationGizmos(
            Vector3 center,
            PointSpawnSettings settings,
            Color gizmoColor,
            bool drawDepthArrow)
        {
            Vector3 checkOrigin = center;

            if (settings.SnapToGround)
            {
                if (drawDepthArrow)
                {
                    DrawDepthArrow(center, settings.GroundCheckDepth, gizmoColor);
                }

                if (!TrySnapToGround(center, settings, out checkOrigin))
                {
                    GizmoShapes.DrawWireSphere(center, 0.25f, Color.red);
                    return;
                }
            }

            if (HasObstacleAt(checkOrigin, settings))
            {
                Vector3 sphereCenter = checkOrigin + Vector3.up * settings.ClearanceRadius;
                GizmoShapes.DrawWireSphere(sphereCenter, settings.ClearanceRadius, Color.red);
            }
        }

        private static void DrawDepthArrow(Vector3 center, float depth, Color baseColor)
        {
            Color depthColor = new Color(baseColor.r, baseColor.g, baseColor.b, 0.65f);
            GizmoShapes.DrawArrow(center, Vector3.down, depth, depthColor);
        }

        private static Quaternion ResolveRotation(Transform origin, SpawnRotationMode rotationMode)
        {
            if (rotationMode == SpawnRotationMode.RandomY)
            {
                return Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
            }

            Vector3 flatForward = origin.forward;
            flatForward.y = 0f;
            return flatForward.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(flatForward.normalized)
                : Quaternion.identity;
        }

        private static Vector3 GenerateLocalOffset(SpawnAreaSettings settings)
        {
            if (settings.Shape == SpawnAreaShape.Circle || settings.Shape == SpawnAreaShape.Cylinder)
            {
                Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * settings.Radius;
                return new Vector3(randomCircle.x, 0f, randomCircle.y);
            }

            float halfX = settings.AreaSize.x * 0.5f;
            float halfZ = settings.AreaSize.y * 0.5f;
            return new Vector3(
                UnityEngine.Random.Range(-halfX, halfX),
                0f,
                UnityEngine.Random.Range(-halfZ, halfZ));
        }

        private static bool TryValidatePoint(
            Vector3 originCenter,
            Vector3 candidatePoint,
            PointSpawnSettings settings,
            bool checkWalls,
            out Vector3 validatedPosition)
        {
            validatedPosition = candidatePoint;

            if (settings.SnapToGround && !TrySnapToGround(candidatePoint, settings, out validatedPosition))
                return false;

            if (settings.ObstacleLayer.value != 0)
            {
                if (checkWalls)
                {
                    Vector3 wallStart = originCenter + Vector3.up * WallCheckHeightOffset;
                    Vector3 wallEnd = validatedPosition + Vector3.up * WallCheckHeightOffset;
                    if (Physics.Linecast(wallStart, wallEnd, settings.ObstacleLayer, QueryTriggerInteraction.Ignore))
                        return false;
                }

                if (HasObstacleAt(validatedPosition, settings))
                    return false;
            }

            return true;
        }

        private static bool TrySnapToGround(Vector3 candidatePoint, PointSpawnSettings settings, out Vector3 snappedPoint)
        {
            settings.GetGroundRayParameters(FlatRayTopPadding, out float topOffset, out float maxDistance);
            Vector3 rayStart = candidatePoint + Vector3.up * topOffset;

            if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit groundHit, maxDistance, settings.GroundLayer, QueryTriggerInteraction.Ignore))
            {
                snappedPoint = groundHit.point;
                return true;
            }

            snappedPoint = candidatePoint;
            return false;
        }

        private static bool HasObstacleAt(Vector3 groundPoint, PointSpawnSettings settings)
        {
            if (settings.ObstacleLayer.value == 0)
                return false;

            Vector3 sphereCenter = groundPoint + Vector3.up * settings.ClearanceRadius;
            return Physics.CheckSphere(sphereCenter, settings.ClearanceRadius, settings.ObstacleLayer, QueryTriggerInteraction.Ignore);
        }
    }
}
