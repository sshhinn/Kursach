using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

namespace SaltEmpire.UI
{
    /// <summary>
    /// Управляет настройками звука: слайдер громкости меняет
    /// уровень мастер-канала AudioMixer (если задан) либо
    /// глобальную громкость AudioListener.volume.
    /// Значение сохраняется между сессиями через PlayerPrefs.
    /// </summary>
    public class SettingsController : MonoBehaviour
    {
        private const string VOLUME_KEY  = "SaltEmpire_MasterVolume";

        [Header("Виджет")]
        [SerializeField] private Slider volumeSlider;

        [Header("Аудио")]
        [Tooltip("Необязательный AudioMixer. Если задан — громкость " +
                 "пишется в его параметр (имя ниже). Иначе используется AudioListener.volume.")]
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private string mixerVolumeParameter = "MasterVolume";

        private void Start()
        {
            float saved = PlayerPrefs.GetFloat(VOLUME_KEY, 0.75f);

            if (volumeSlider != null)
            {
                volumeSlider.minValue = 0f;
                volumeSlider.maxValue = 1f;
                volumeSlider.value = saved;
                volumeSlider.onValueChanged.AddListener(SetVolume);
            }

            SetVolume(saved);
        }

        /// <summary>Применить громкость и сохранить в PlayerPrefs.</summary>
        public void SetVolume(float linear)
        {
            linear = Mathf.Clamp01(linear);

            if (mixer != null)
            {
                // Логарифмическое преобразование 0..1 → -80..0 дБ
                float db = Mathf.Log10(Mathf.Max(linear, 0.0001f)) * 20f;
                mixer.SetFloat(mixerVolumeParameter, db);
            }
            else
            {
                AudioListener.volume = linear;
            }

            PlayerPrefs.SetFloat(VOLUME_KEY, linear);
        }
    }
}
