using System;
using UnityEngine;
using UnityEngine.UI;

namespace HomeWork3
{
    /// Меняет картинки Toggle для состояний «вкл» и «выкл».
    /// Selected всегда совпадает с текущим состоянием: у включённой кнопки это картинка On.
    [RequireComponent(typeof(Toggle))]
    public class ToggleVisual : MonoBehaviour
    {
        [Serializable]
        public class Look
        {
            public Sprite normal;
            public Sprite hover;
            public Sprite pressed;
        }

        [SerializeField] private Look off;
        [SerializeField] private Look on;
        [SerializeField] private RectTransform arrow; // необязательно: стрелка переворачивается

        private Toggle toggle;

        private void OnEnable()
        {
            toggle = GetComponent<Toggle>();
            toggle.onValueChanged.AddListener(Show);
            Show(toggle.isOn);
        }

        private void OnDisable()
        {
            toggle.onValueChanged.RemoveListener(Show);
        }

        private void Show(bool isOn)
        {
            Look look = isOn ? on : off;
            toggle.image.sprite = look.normal;

            SpriteState state = toggle.spriteState;
            state.highlightedSprite = look.hover;
            state.pressedSprite = look.pressed;
            state.selectedSprite = look.normal;
            toggle.spriteState = state;

            if (arrow != null)
                arrow.localScale = new Vector3(1f, isOn ? -1f : 1f, 1f);
        }
    }
}
