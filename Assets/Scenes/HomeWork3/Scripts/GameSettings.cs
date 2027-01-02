using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HomeWork3
{
    /// Связывает элементы окна настроек с игрой и сохраняет значения.
    public class GameSettings : MonoBehaviour
    {
        private const string Prefix = "HomeWork3.";

        [Header("Ползунки (0..1)")]
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider brightnessSlider;
        [SerializeField] private Slider windSlider;
        [SerializeField] private Slider animationSlider;

        [Header("Переключатели")]
        [SerializeField] private Toggle muteToggle;
        [SerializeField] private Toggle statBarsToggle;
        [SerializeField] private Toggle cloudsToggle;
        [SerializeField] private Toggle fpsToggle;
        [SerializeField] private Toggle fullscreenToggle;

        [Header("Время суток")]
        [SerializeField] private Button previousTimeButton;
        [SerializeField] private Button nextTimeButton;
        [SerializeField] private TMP_Text timeText;

        [Header("Другие кнопки")]
        [SerializeField] private Button resetButton;
        [SerializeField] private Button[] clickSoundButtons;
        [SerializeField] private Toggle[] clickSoundToggles;

        [Header("Чем управляем")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip clickSound;
        [SerializeField] private Image brightnessOverlay;
        [SerializeField] private SceneLook sceneLook;
        [SerializeField] private Animator character;
        [SerializeField] private GameObject statBars;
        [SerializeField] private TMP_Text fpsText;

        private Slider[] sliders;
        private Toggle[] toggles;
        private float[] sliderDefaults;
        private bool[] toggleDefaults;
        private int timeIndex;
        private bool ready;
        private float nextClickTime;
        private float fpsTimer;
        private int fpsFrames;

        private void Start()
        {
            sliders = new[] { masterSlider, musicSlider, sfxSlider, brightnessSlider, windSlider, animationSlider };
            toggles = new[] { muteToggle, statBarsToggle, cloudsToggle, fpsToggle, fullscreenToggle };

            // Значения, выставленные в сцене, считаются настройками по умолчанию.
            sliderDefaults = new float[sliders.Length];
            toggleDefaults = new bool[toggles.Length];

            for (int i = 0; i < sliders.Length; i++)
            {
                sliderDefaults[i] = sliders[i].value;
                sliders[i].value = PlayerPrefs.GetFloat(Prefix + sliders[i].name, sliders[i].value);
                sliders[i].onValueChanged.AddListener(OnSliderChanged);
            }

            for (int i = 0; i < toggles.Length; i++)
            {
                toggleDefaults[i] = toggles[i].isOn;
                toggles[i].isOn = PlayerPrefs.GetInt(Prefix + toggles[i].name, toggles[i].isOn ? 1 : 0) == 1;
                toggles[i].onValueChanged.AddListener(OnToggleChanged);
            }

            timeIndex = PlayerPrefs.GetInt(Prefix + "Time", 0);
            previousTimeButton.onClick.AddListener(() => ChangeTime(-1));
            nextTimeButton.onClick.AddListener(() => ChangeTime(1));
            resetButton.onClick.AddListener(ResetToDefaults);
            foreach (Button button in clickSoundButtons)
                button.onClick.AddListener(PlayClick);
            foreach (Toggle toggle in clickSoundToggles)
                toggle.onValueChanged.AddListener(isOn => PlayClick());

            Apply();
            ready = true;
        }

        private void Update()
        {
            fpsFrames++;
            fpsTimer += Time.unscaledDeltaTime;
            if (fpsTimer < 0.5f) return;
            fpsText.text = "FPS: " + Mathf.RoundToInt(fpsFrames / fpsTimer);
            fpsFrames = 0;
            fpsTimer = 0f;
        }

        private void OnSliderChanged(float value)
        {
            Changed();
        }

        private void OnToggleChanged(bool value)
        {
            Changed();
        }

        private void ChangeTime(int step)
        {
            timeIndex += step;
            Changed();
        }

        private void Changed()
        {
            if (!ready) return;
            Apply();
            Save();
            PlayClick();
        }

        private void Apply()
        {
            AudioListener.volume = muteToggle.isOn ? 0f : masterSlider.value;
            musicSource.volume = musicSlider.value;
            sfxSource.volume = sfxSlider.value;

            // 50% — обычная картинка, меньше — темнее, больше — светлее.
            float light = brightnessSlider.value * 2f - 1f;
            brightnessOverlay.color = light < 0f
                ? new Color(0f, 0f, 0f, -light * 0.7f)
                : new Color(1f, 1f, 1f, light * 0.35f);

            sceneLook.WindSpeed = windSlider.value * 2f;
            sceneLook.SetCloudsVisible(cloudsToggle.isOn);
            character.speed = animationSlider.value * 2f; // 50% — обычная скорость

            statBars.SetActive(statBarsToggle.isOn);
            fpsText.gameObject.SetActive(fpsToggle.isOn);
            if (Screen.fullScreen != fullscreenToggle.isOn)
                Screen.fullScreen = fullscreenToggle.isOn;

            timeIndex = sceneLook.SetTime(timeIndex);
            timeText.text = sceneLook.TimeName;

            foreach (Slider slider in sliders)
            {
                Transform label = slider.transform.parent.Find("Value");
                if (label != null)
                    label.GetComponent<TMP_Text>().text = Mathf.RoundToInt(slider.value * 100f) + "%";
            }
        }

        private void Save()
        {
            foreach (Slider slider in sliders)
                PlayerPrefs.SetFloat(Prefix + slider.name, slider.value);
            foreach (Toggle toggle in toggles)
                PlayerPrefs.SetInt(Prefix + toggle.name, toggle.isOn ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "Time", timeIndex);
        }

        private void ResetToDefaults()
        {
            ready = false;
            for (int i = 0; i < sliders.Length; i++) sliders[i].value = sliderDefaults[i];
            for (int i = 0; i < toggles.Length; i++) toggles[i].isOn = toggleDefaults[i];
            timeIndex = 0;
            ready = true;
            Changed();
        }

        private void PlayClick()
        {
            // Пауза между звуками, чтобы ползунок не трещал при перетаскивании.
            if (Time.unscaledTime < nextClickTime) return;
            nextClickTime = Time.unscaledTime + 0.1f;
            sfxSource.PlayOneShot(clickSound);
        }
    }
}
