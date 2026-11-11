using UnityEngine;
using UnityEngine.UI;

namespace LuckyDice
{
    /// <summary>Damage / dice numbers that drift upward and fade out.</summary>
    public class FloatingText : MonoBehaviour
    {
        public HudUI Owner;
        public float Life = 0.7f;

        RectTransform rt;
        Text text;
        float t;

        void Awake()
        {
            rt = GetComponent<RectTransform>();
            text = GetComponent<Text>();
        }

        void Update()
        {
            t += Time.deltaTime;
            rt.anchoredPosition += Vector2.up * 110f * Time.deltaTime;
            var c = text.color;
            c.a = Mathf.Clamp01(1f - t / Life);
            text.color = c;
            if (t >= Life) Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (Owner != null) Owner.FloatDied();
        }
    }
}
