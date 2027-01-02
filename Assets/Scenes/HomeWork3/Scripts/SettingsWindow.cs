using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HomeWork3
{
    /// Открывает и закрывает окно настроек с короткой анимацией.
    public class SettingsWindow : MonoBehaviour
    {
        [Header("Окно")]
        [SerializeField] private GameObject window;      // весь слой окна вместе с затемнением
        [SerializeField] private CanvasGroup canvasGroup; // прозрачность
        [SerializeField] private RectTransform panel;     // то, что увеличивается при открытии

        [Header("Кнопки")]
        [SerializeField] private Button openButton;
        [SerializeField] private Button[] closeButtons;   // крестик, OK и клик по затемнению

        [Header("Анимация")]
        [SerializeField, Range(0.05f, 1f)] private float duration = 0.25f;

        private bool isOpen;
        private Coroutine routine;

        private void Awake()
        {
            openButton.onClick.AddListener(Open);
            foreach (Button button in closeButtons)
                button.onClick.AddListener(Close);

            window.SetActive(false);
        }

        private void Start()
        {
            FixInputModule();
        }

        private void Update()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape))
                Toggle();
#endif
        }

        public void Toggle()
        {
            if (isOpen) Close();
            else Open();
        }

        public void Open()
        {
            if (isOpen) return;
            isOpen = true;
            window.SetActive(true);
            Play(1f);
        }

        public void Close()
        {
            if (!isOpen) return;
            isOpen = false;
            Play(0f);
        }

        private void Play(float target)
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(Animate(target));
        }

        private IEnumerator Animate(float target)
        {
            canvasGroup.interactable = false;
            float start = target > 0.5f && canvasGroup.alpha >= 1f ? 0f : canvasGroup.alpha;

            for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
            {
                SetState(Mathf.Lerp(start, target, time / duration));
                yield return null;
            }

            SetState(target);
            canvasGroup.interactable = isOpen;
            window.SetActive(isOpen);
            routine = null;
        }

        private void SetState(float value)
        {
            canvasGroup.alpha = value;
            float eased = 1f - (1f - value) * (1f - value);
            panel.localScale = Vector3.one * Mathf.Lerp(0.8f, 1f, eased);
        }

        // Если в проекте включён только новый Input System, старый модуль ввода не работает.
        private static void FixInputModule()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var type = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            EventSystem system = EventSystem.current;
            if (type == null || system == null || system.GetComponent(type) != null) return;
            var old = system.GetComponent<StandaloneInputModule>();
            if (old != null) DestroyImmediate(old);
            system.gameObject.AddComponent(type);
#endif
        }
    }
}
