using UnityEngine;

namespace LuckyDice
{
    /// <summary>Top-down player: WASD to move, mouse to aim. Armor soaks damage before health.</summary>
    public class PlayerController : MonoBehaviour
    {
        public const float Radius = 0.45f;

        public float Health;
        public float MaxHealth;
        public float Armor;
        public float MaxArmor;
        public Vector2 Aim = Vector2.right;

        SpriteRenderer body;
        Transform pointer;
        float hurtFlash;
        static readonly Color BodyColor = new Color(0.98f, 0.86f, 0.3f);

        public static PlayerController Create(Transform parent)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(parent, false);
            var p = go.AddComponent<PlayerController>();

            p.MaxHealth = p.Health = GameConfig.PlayerMaxHealth;
            p.MaxArmor = p.Armor = GameConfig.PlayerMaxArmor;

            p.body = SpriteFactory.Make("Body", SpriteFactory.Circle, BodyColor, new Vector2(Radius * 2f, Radius * 2f), 10, go.transform);
            var ptr = SpriteFactory.Make("Pointer", SpriteFactory.Square, Color.white, new Vector2(0.55f, 0.18f), 11, go.transform);
            p.pointer = ptr.transform;
            return p;
        }

        public void Tick(float dt, Camera cam)
        {
            Vector2 pos = (Vector2)transform.position + GameInput.Move() * GameConfig.PlayerSpeed * dt;
            float lim = GameConfig.ArenaHalfSize - Radius;
            pos.x = Mathf.Clamp(pos.x, -lim, lim);
            pos.y = Mathf.Clamp(pos.y, -lim, lim);
            transform.position = pos;

            Vector2 ptr = GameInput.Pointer();
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(ptr.x, ptr.y, Mathf.Abs(cam.transform.position.z)));
            Vector2 d = (Vector2)world - pos;
            if (d.sqrMagnitude > 0.01f) Aim = d.normalized;

            pointer.localPosition = new Vector3(Aim.x, Aim.y, 0f) * 0.65f;
            pointer.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(Aim.y, Aim.x) * Mathf.Rad2Deg);

            hurtFlash = Mathf.Max(0f, hurtFlash - dt * 4f);
            body.color = Color.Lerp(BodyColor, new Color(1f, 0.25f, 0.25f), hurtFlash);
        }

        public void TakeDamage(float amount)
        {
            if (Armor > 0f)
            {
                float soak = Mathf.Min(Armor, amount);
                Armor -= soak;
                amount -= soak;
            }
            Health = Mathf.Max(0f, Health - amount);
            hurtFlash = 1f;
        }

        public void FullRegeneration()
        {
            Health = MaxHealth;
            Armor = MaxArmor;
        }
    }
}
