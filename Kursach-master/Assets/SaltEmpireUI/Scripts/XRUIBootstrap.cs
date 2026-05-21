using UnityEngine;
using UnityEngine.EventSystems;

namespace SaltEmpire.UI
{
    /// <summary>
    /// Гарантирует, что в сцене присутствует EventSystem с
    /// XR UI Input Module — без него UI не реагирует на лучи XR-контроллеров.
    /// Подключается к любому persistent-объекту в сцене (например, к корню XR Origin).
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class XRUIBootstrap : MonoBehaviour
    {
        // Полные имена типов из пакета com.unity.xr.interaction.toolkit.
        // Имя сборки не указываем — Type.GetType при наличии короткого имени
        // пройдёт по всем загруженным сборкам в Unity.
        private const string XR_INPUT_MODULE_TYPE =
            "UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule, Unity.XR.Interaction.Toolkit";

        private void Awake()
        {
            var eventSystem = FindObjectOfType<EventSystem>();
            if (eventSystem == null)
            {
                var go = new GameObject("EventSystem");
                eventSystem = go.AddComponent<EventSystem>();
            }

            var xrModuleType = System.Type.GetType(XR_INPUT_MODULE_TYPE);
            if (xrModuleType == null)
            {
                Debug.LogWarning("[SaltEmpire] XR Interaction Toolkit не обнаружен в проекте. " +
                                 "Установите пакет com.unity.xr.interaction.toolkit через Package Manager.");
                return;
            }

            if (eventSystem.GetComponent(xrModuleType) != null) return;

            // Удаляем стандартный модуль ввода, чтобы он не конкурировал с XR-модулем
            var legacy = eventSystem.GetComponent<StandaloneInputModule>();
            if (legacy != null) Destroy(legacy);

            eventSystem.gameObject.AddComponent(xrModuleType);
        }
    }
}
