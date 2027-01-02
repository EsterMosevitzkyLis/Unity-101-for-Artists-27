using UnityEngine;
using UnityEngine.UI;

namespace HomeWork3
{
    /// Вариант фона в панели. Apply вызывается из Toggle → On Value Changed (Dynamic bool).
    public class BackgroundOption : MonoBehaviour
    {
        [SerializeField] private Image thumbnail;      // картинка на самой кнопке
        [SerializeField] private Image iconBackground; // фон в иконке персонажа

        public void Apply(bool isOn)
        {
            if (isOn)
                iconBackground.sprite = thumbnail.sprite;
        }
    }
}
