using System.Collections.Generic;
using UnityEngine;

namespace Game.Utils
{
    /// <summary>
    /// Сервис централизованного обновления всех зарегистрированных <see cref="ITickable"/> моделей и систем на сцене.
    /// Поддерживает безопасное добавление и удаление элементов во время обхода и режим паузы.
    /// </summary>
    public class TickService : MonoBehaviour, ITickService
    {
        private readonly List<ITickable> _tickables = new();
        private readonly List<ITickable> _pendingAdd = new();
        private readonly List<ITickable> _pendingRemove = new();

        private bool _isIterating;

        /// <inheritdoc />
        public bool IsPaused { get; private set; }

        /// <inheritdoc />
        public void SetPaused(bool isPaused)
        {
            IsPaused = isPaused;
        }

        /// <inheritdoc />
        public void Register(ITickable tickable)
        {
            if (tickable == null)
                return;

            if (_isIterating)
            {
                _pendingRemove.Remove(tickable);
                if (!_tickables.Contains(tickable) && !_pendingAdd.Contains(tickable))
                {
                    _pendingAdd.Add(tickable);
                }
                return;
            }

            if (!_tickables.Contains(tickable))
            {
                _tickables.Add(tickable);
            }
        }

        /// <inheritdoc />
        public void Unregister(ITickable tickable)
        {
            if (tickable == null)
                return;

            if (_isIterating)
            {
                _pendingAdd.Remove(tickable);
                if (_tickables.Contains(tickable) && !_pendingRemove.Contains(tickable))
                {
                    _pendingRemove.Add(tickable);
                }
                return;
            }

            _tickables.Remove(tickable);
        }

        private void Update()
        {
            if (IsPaused)
                return;

            float deltaTime = Time.deltaTime;

            _isIterating = true;
            for (int i = 0; i < _tickables.Count; i++)
            {
                _tickables[i].Tick(deltaTime);
            }
            _isIterating = false;

            FlushPendingChanges();
        }

        private void FlushPendingChanges()
        {
            if (_pendingRemove.Count > 0)
            {
                for (int i = 0; i < _pendingRemove.Count; i++)
                {
                    _tickables.Remove(_pendingRemove[i]);
                }
                _pendingRemove.Clear();
            }

            if (_pendingAdd.Count > 0)
            {
                for (int i = 0; i < _pendingAdd.Count; i++)
                {
                    ITickable item = _pendingAdd[i];
                    if (!_tickables.Contains(item))
                    {
                        _tickables.Add(item);
                    }
                }
                _pendingAdd.Clear();
            }
        }
    }
}
