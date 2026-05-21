using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaltEmpire.UI
{
    /// <summary>
    /// Контроллер главного меню игры «Соляная империя».
    /// Привязывается к корневому Canvas главного меню и обрабатывает
    /// нажатия кнопок Старт / Настройки / Выход.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Сцены")]
        [Tooltip("Имя сцены, которая загружается по кнопке «Начать игру». " +
                 "Эта сцена должна быть добавлена в Build Settings.")]
        [SerializeField] private string gameSceneName = "MineLevel_01";

        [Header("Панели меню")]
        [Tooltip("Корневой объект главной панели (видна по умолчанию).")]
        [SerializeField] private GameObject mainPanel;
        [Tooltip("Корневой объект панели настроек (по умолчанию скрыта).")]
        [SerializeField] private GameObject settingsPanel;

        private void Start()
        {
            // На случай, если в редакторе забыли выключить панель настроек
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (mainPanel != null) mainPanel.SetActive(true);
        }

        /// <summary>Старт игры: загрузка первого уровня шахты.</summary>
        public void StartGame()
        {
            if (string.IsNullOrEmpty(gameSceneName))
            {
                Debug.LogError("[MainMenu] Имя игровой сцены не задано.");
                return;
            }
            SceneManager.LoadScene(gameSceneName);
        }

        /// <summary>Открыть панель настроек.</summary>
        public void OpenSettings()
        {
            if (mainPanel != null) mainPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(true);
        }

        /// <summary>Вернуться из настроек в главное меню.</summary>
        public void CloseSettings()
        {
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (mainPanel != null) mainPanel.SetActive(true);
        }

        /// <summary>
        /// Корректный выход из игры.
        /// В редакторе останавливает Play-mode, в собранной игре — закрывает приложение.
        /// </summary>
        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
