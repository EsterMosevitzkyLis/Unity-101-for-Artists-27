using System;
using UnityEngine;

namespace HomeWork3
{
    /// Время суток (цвета спрайтов) и движение облаков.
    public class SceneLook : MonoBehaviour
    {
        [Serializable]
        public class TimeOfDay
        {
            public string name = "DAY";
            public Color background = Color.white;
            public Color ground = Color.white;
            public Color props = Color.white;
            public Color clouds = Color.white;
            public Color character = Color.white;
        }

        [Header("Группы спрайтов")]
        [SerializeField] private Transform backgroundGroup;
        [SerializeField] private Transform groundGroup;
        [SerializeField] private Transform propsGroup;
        [SerializeField] private Transform cloudsGroup;
        [SerializeField] private Transform characterGroup;

        [Header("Варианты времени суток")]
        [SerializeField] private TimeOfDay[] times;

        [Header("Облака")]
        [SerializeField] private float cloudEdge = 13f; // за этой границей облако переходит на другую сторону

        public float WindSpeed { get; set; } = 1f;
        public string TimeName { get; private set; } = "";

        /// Включает вариант и возвращает его номер (по кругу).
        public int SetTime(int index)
        {
            index = (index % times.Length + times.Length) % times.Length;
            TimeOfDay time = times[index];
            TimeName = time.name;
            Paint(backgroundGroup, time.background);
            Paint(groundGroup, time.ground);
            Paint(propsGroup, time.props);
            Paint(cloudsGroup, time.clouds);
            Paint(characterGroup, time.character);
            return index;
        }

        public void SetCloudsVisible(bool visible)
        {
            cloudsGroup.gameObject.SetActive(visible);
        }

        private void Update()
        {
            int number = 0;
            foreach (Transform cloud in cloudsGroup)
            {
                float speed = 0.35f + 0.12f * (number % 3); // разная скорость даёт глубину
                Vector3 position = cloud.localPosition;
                position.x += speed * WindSpeed * Time.deltaTime;
                if (position.x > cloudEdge) position.x -= cloudEdge * 2f;
                cloud.localPosition = position;
                number++;
            }
        }

        private static void Paint(Transform group, Color color)
        {
            foreach (SpriteRenderer sprite in group.GetComponentsInChildren<SpriteRenderer>(true))
                sprite.color = color;
        }
    }
}
