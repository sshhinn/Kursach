using UnityEngine;

namespace SaltEmpire.Gameplay
{
    /// <summary>
    /// Состояние игрока-шахтёра. Хранит здоровье, количество и максимальную
    /// вместимость соли, количество убитых монстров и уровень кирки.
    /// На реальном проекте этот класс может быть заменён на ScriptableObject
    /// или сетевой State, но интерфейс полей нужно сохранить —
    /// на него ссылается HUDController.
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [Header("Здоровье")]
        public float MaxHealth = 100f;
        public float CurrentHealth = 100f;

        [Header("Соль")]
        [Tooltip("Текущее количество соли в рюкзаке (кг)")]
        public int SaltAmount = 0;
        [Tooltip("Максимальная вместимость рюкзака (кг)")]
        public int SaltCapacity = 50;

        [Header("Бой")]
        [Tooltip("Сколько монстров убил игрок за текущий забег")]
        public int MonstersKilled = 0;

        [Header("Снаряжение")]
        public int PickaxeLevel = 1;

        /// <summary>
        /// Безопасное добавление соли — не превышает вместимость рюкзака.
        /// Возвращает фактически добавленное количество.
        /// </summary>
        public int AddSalt(int amount)
        {
            int added = Mathf.Min(amount, SaltCapacity - SaltAmount);
            SaltAmount += added;
            return added;
        }

        /// <summary>
        /// Получение урона. Здоровье не падает ниже нуля.
        /// </summary>
        public void TakeDamage(float damage)
        {
            CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);
        }

        /// <summary>
        /// Зарегистрировать убийство монстра. Вызывается из логики боя
        /// (например, из обработчика смерти монстра).
        /// </summary>
        public void RegisterMonsterKill()
        {
            MonstersKilled++;
        }
    }
}
