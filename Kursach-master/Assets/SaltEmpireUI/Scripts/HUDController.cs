using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SaltEmpire.Gameplay;

namespace SaltEmpire.UI
{
    /// <summary>
    /// HUD шахтёра: отображает здоровье, счётчик убитых монстров
    /// и количество добытой соли. Canvas, к которому крепится этот скрипт,
    /// размещается на запястье левой руки игрока (как дочерний объект
    /// соответствующего XR-контроллера).
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Виджеты")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI monsterCounterText;
        [SerializeField] private TextMeshProUGUI saltCounterText;

        [Header("Источник данных")]
        [Tooltip("Ссылка на компонент PlayerStats игрока. " +
                 "Если не задана — будет найдена через FindObjectOfType при старте.")]
        [SerializeField] private PlayerStats player;

        private void Awake()
        {
            if (player == null)
            {
                player = FindObjectOfType<PlayerStats>();
            }
        }

        private void Update()
        {
            if (player == null) return;

            if (healthBar != null && player.MaxHealth > 0f)
            {
                healthBar.value = player.CurrentHealth / player.MaxHealth;
            }

            if (monsterCounterText != null)
            {
                monsterCounterText.text = $"Монстров убито: {player.MonstersKilled}";
            }

            if (saltCounterText != null)
            {
                saltCounterText.text = $"Соль: {player.SaltAmount}/{player.SaltCapacity} кг";
            }
        }
    }
}
