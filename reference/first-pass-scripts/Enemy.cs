using UnityEngine;

namespace LuckyDice
{
    public enum EnemyKind { Grunt, Runner, Brute }

    public class Enemy : MonoBehaviour
    {
        public EnemyKind Kind;
        public float Health;
        public float MaxHealth;
        public float Speed;
        public float ContactDamage;
        public float Radius;
        public int Souls;
        public int ScoreValue;
        public float AttackTimer;

        SpriteRenderer sr;
        Color baseColor;
        float flash;

        public bool CanAttack { get { return AttackTimer <= 0f; } }

        /// <param name="difficulty">0 at dusk, 1 at dawn. Scales health, speed and damage.</param>
        public static Enemy Create(Transform parent, EnemyKind kind, Vector2 pos, float difficulty)
        {
            var go = new GameObject(kind.ToString());
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var e = go.AddComponent<Enemy>();
            e.Kind = kind;

            float hp, spd, dmg, rad;
            Color col;
            switch (kind)
            {
                case EnemyKind.Runner:
                    hp = 14f; spd = 3.8f; dmg = 6f; rad = 0.3f;
                    col = new Color(0.98f, 0.6f, 0.2f);
                    e.Souls = 2; e.ScoreValue = 8;
                    break;
                case EnemyKind.Brute:
                    hp = 140f; spd = 1.5f; dmg = 18f; rad = 0.75f;
                    col = new Color(0.6f, 0.3f, 0.9f);
                    e.Souls = 12; e.ScoreValue = 40;
                    break;
                default:
                    hp = 30f; spd = 2.3f; dmg = 8f; rad = 0.4f;
                    col = new Color(0.9f, 0.3f, 0.38f);
                    e.Souls = 3; e.ScoreValue = 10;
                    break;
            }

            e.MaxHealth = e.Health = hp * (1f + difficulty * GameConfig.EnemyHealthGrowth);
            e.Speed = spd * (1f + difficulty * GameConfig.EnemySpeedGrowth) * Random.Range(0.9f, 1.1f);
            e.ContactDamage = dmg * (1f + difficulty * GameConfig.EnemyDamageGrowth);
            e.Radius = rad;
            e.AttackTimer = 0.4f;
            e.baseColor = col;

            e.sr = SpriteFactory.Make("Body", SpriteFactory.Circle, col, new Vector2(rad * 2f, rad * 2f), 5, go.transform);
            // two little eyes for personality
            SpriteFactory.Make("EyeL", SpriteFactory.Circle, Color.white, new Vector2(rad * 0.5f, rad * 0.5f), 6, go.transform).transform.localPosition = new Vector3(-rad * 0.35f, rad * 0.2f, 0f);
            SpriteFactory.Make("EyeR", SpriteFactory.Circle, Color.white, new Vector2(rad * 0.5f, rad * 0.5f), 6, go.transform).transform.localPosition = new Vector3(rad * 0.35f, rad * 0.2f, 0f);
            return e;
        }

        public void Tick(float dt, Vector2 playerPos, float speedMul, bool debuffed)
        {
            AttackTimer -= dt;

            Vector2 pos = transform.position;
            Vector2 to = playerPos - pos;
            float d = to.magnitude;
            if (d > 0.01f)
            {
                pos += to / d * (Speed * speedMul * dt);
                transform.position = pos;
            }

            if (flash > 0f) flash -= dt;
            Color target = debuffed ? Color.Lerp(baseColor, new Color(0.4f, 0.65f, 1f), 0.65f) : baseColor;
            sr.color = flash > 0f ? Color.white : target;
        }

        /// <summary>Returns true if this hit killed the enemy.</summary>
        public bool TakeDamage(float amount)
        {
            Health -= amount;
            flash = 0.08f;
            return Health <= 0f;
        }
    }
}
