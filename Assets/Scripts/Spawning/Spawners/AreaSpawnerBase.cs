using System.Collections.Generic;
using Game.Utils;
using Reflex.Attributes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Spawning.Spawners
{
    /// <summary>
    /// Базовый групповой спавнер с поддержкой плоских и объёмных областей (<see cref="SpawnAreaSettings"/>),
    /// режимов <see cref="SpawnSourceMode.Manual"/> / <see cref="SpawnSourceMode.Preset"/>
    /// и ограничения общего количества объектов в области.
    /// </summary>
    /// <typeparam name="TEntry">Тип записи спавна.</typeparam>
    /// <typeparam name="TPreset">Тип ScriptableObject-пресета спавнера.</typeparam>
    public abstract class AreaSpawnerBase<TEntry, TPreset> : SpawnerBase
        where TPreset : SpawnerPresetConfig<TEntry>
    {
        [Header("Область и правила размещения")]
        [SerializeField] private SpawnAreaSettings _areaSettings = new();

        [Header("Лимит объектов в области")]
        [Tooltip("Ограничивать ли общее количество заспавненных объектов в области (в режиме Point всегда спавнится 1 случайный объект).")]
        [SerializeField] private bool _limitTotalCount;

        [EnableIf("_limitTotalCount")]
        [Tooltip("Максимальное суммарное количество объектов, которое может создать этот спавнер за один запуск.")]
        [Min(1)][SerializeField] private int _maxTotalCount = 5;

        [Header("Состав спавна")]
        [SerializeField] private SpawnSourceMode _sourceMode = SpawnSourceMode.Manual;

        [EnableIf("_sourceMode", (int)SpawnSourceMode.Manual)]
        [SerializeField] private List<TEntry> _manualEntries = new();

        [EnableIf("_sourceMode", (int)SpawnSourceMode.Preset)]
        [SerializeField] private TPreset _presetConfig;

        private ISpawnPointResolver _pointResolver;

        /// <summary>
        /// Внедряет сервис подбора безопасных точек спавна через DI.
        /// </summary>
        /// <param name="pointResolver">Сервис расчёта позиций и проверки препятствий.</param>
        [Inject]
        public void Init(ISpawnPointResolver pointResolver)
        {
            _pointResolver = pointResolver;
        }

        /// <inheritdoc />
        protected override void OnSpawnRequested()
        {
            IReadOnlyList<TEntry> activeEntries = GetActiveEntries();
            if (activeEntries == null)
                return;

            // В точечном режиме игнорируем количество и спавним ровно 1 случайный элемент из списка
            if (_areaSettings.Shape == SpawnAreaShape.Point)
            {
                TEntry randomEntry = activeEntries[Random.Range(0, activeEntries.Count)];
                SpawnSingleFromEntry(randomEntry);
                return;
            }

            // Собираем пул кандидатов с учётом индивидуального лимита Count каждой записи
            var candidatePool = new List<TEntry>();
            for (int i = 0; i < activeEntries.Count; i++)
            {
                TEntry entry = activeEntries[i];
                int entryCount = Mathf.Max(1, GetEntryCount(entry));
                for (int c = 0; c < entryCount; c++)
                {
                    candidatePool.Add(entry);
                }
            }

            int totalToSpawn = candidatePool.Count;
            if (_limitTotalCount)
            {
                totalToSpawn = Mathf.Min(totalToSpawn, Mathf.Max(1, _maxTotalCount));

                // Перемешиваем пул (Фишер — Йейтс), чтобы при капе выбиралась случайная комбинация из всех записей
                for (int i = candidatePool.Count - 1; i > 0; i--)
                {
                    int swapIndex = Random.Range(0, i + 1);
                    (candidatePool[i], candidatePool[swapIndex]) = (candidatePool[swapIndex], candidatePool[i]);
                }
            }

            for (int i = 0; i < totalToSpawn; i++)
            {
                SpawnSingleFromEntry(candidatePool[i]);
            }
        }

        /// <summary>
        /// Пытается подобрать свободную позицию и ориентацию внутри настроенной области спавна.
        /// </summary>
        protected bool TryGetAreaPose(out Vector3 position, out Quaternion rotation)
        {
            if (_pointResolver == null)
            {
                position = transform.position;
                rotation = transform.rotation;
                return false;
            }

            return _pointResolver.TryResolvePose(transform, _areaSettings, out position, out rotation);
        }

        /// <summary>
        /// Возвращает максимальное количество объектов для указанной записи.
        /// </summary>
        protected abstract int GetEntryCount(TEntry entry);

        /// <summary>
        /// Создаёт один экземпляр объекта по переданной записи спавна.
        /// </summary>
        protected abstract void SpawnSingleFromEntry(TEntry entry);

        /// <inheritdoc />
        protected override void OnDrawGizmos()
        {
            SpawnPointResolver.DrawAreaGizmos(transform, _areaSettings, GizmoColor);
        }

        private IReadOnlyList<TEntry> GetActiveEntries()
        {
            IReadOnlyList<TEntry> entries;

            if (_sourceMode == SpawnSourceMode.Preset)
            {
                if (_presetConfig == null)
                {
                    Debug.LogWarning($"[{GetType().Name}] Выбран режим Preset, но не назначен конфиг у {name}!", this);
                    return null;
                }

                entries = _presetConfig.Entries;
            }
            else
            {
                entries = _manualEntries;
            }

            if (entries == null || entries.Count == 0)
            {
                Debug.LogWarning($"[{GetType().Name}] Список записей для спавна пуст у {name} (режим: {_sourceMode})!", this);
                return null;
            }

            return entries;
        }
    }
}
