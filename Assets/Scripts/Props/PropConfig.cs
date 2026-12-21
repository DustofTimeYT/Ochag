using UnityEngine;

namespace Game.Props
{
    /// <summary>
    /// Конфигурация интерактивного или разрушаемого объекта окружения (пропса) для спавна.
    /// </summary>
    [CreateAssetMenu(fileName = "NewPropConfig", menuName = "Game/Props/Prop Config")]
    public class PropConfig : ScriptableObject
    {
        [Header("Префаб объекта")]
        [Tooltip("Префаб пропса для создания на сцене (например, пугало, бочка, ящик).")]
        [SerializeField] private GameObject _prefab;

        /// <summary>
        /// Префаб пропса для инстанцирования через фабрику.
        /// </summary>
        public GameObject Prefab => _prefab;
    }
}
