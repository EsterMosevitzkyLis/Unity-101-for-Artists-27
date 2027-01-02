using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HomeWork3
{
    /// Полоска HP или Energy. Меняй Value в Inspector или тяни полоску мышкой в игре.
    [ExecuteAlways]
    public class StatBar : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] private float value = 100f;
        [SerializeField] private float speed = 80f; // единиц в секунду
        [SerializeField] private Slider slider;     // Min 0, Max 100
        [SerializeField] private TMP_Text label;

        private void OnEnable()
        {
            if (Application.isPlaying)
                slider.onValueChanged.AddListener(OnDragged);
        }

        private void OnDisable()
        {
            if (Application.isPlaying)
                slider.onValueChanged.RemoveListener(OnDragged);
        }

        private void Update()
        {
            if (slider == null || label == null) return;

            float shown = Application.isPlaying
                ? Mathf.MoveTowards(slider.value, value, speed * Time.deltaTime)
                : value;

            if (!Mathf.Approximately(shown, slider.value))
                slider.SetValueWithoutNotify(shown);

            string text = Mathf.RoundToInt(shown) + "/100";
            if (label.text != text) label.text = text;
        }

        public void Add(float amount)
        {
            value = Mathf.Clamp(value + amount, 0f, 100f);
        }

        private void OnDragged(float newValue)
        {
            value = newValue;
        }
    }
}
