using System.Collections.Generic;
using UnityEngine;

namespace LuckyDice
{
    /// <summary>A rolled shot. Bigger dice roll = bigger, more damaging projectile.</summary>
    public class Projectile : MonoBehaviour
    {
        public Vector2 Direction;
        public float Damage;
        public float Radius;
        public int Pierce;
        public float Life = 1.3f;
        public readonly HashSet<Enemy> AlreadyHit = new HashSet<Enemy>();

        public static Projectile Create(Transform parent, Vector2 pos, Vector2 dir, float damage, int roll, bool crit)
        {
            var go = new GameObject("Shot");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var p = go.AddComponent<Projectile>();
            p.Direction = dir;
            p.Damage = damage;
            p.Pierce = GameConfig.ProjectilePierce;
            p.Radius = 0.16f + 0.035f * roll;
            Color c = crit ? new Color(1f, 0.85f, 0.2f) : new Color(0.7f, 0.95f, 1f);
            SpriteFactory.Make("Orb", SpriteFactory.Circle, c, new Vector2(p.Radius * 2f, p.Radius * 2f), 8, go.transform);
            return p;
        }

        public void Tick(float dt)
        {
            transform.position += (Vector3)(Direction * GameConfig.ProjectileSpeed * dt);
            Life -= dt;
        }
    }
}
