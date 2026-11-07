using UnityEngine;

namespace XBlitz.Patches
{
    internal class BlitzIgnite : MonoBehaviour
    {
        public const float Duration = 3f;
        public const float TickInterval = 1f;
        public const float TickDamage = 10f;

        private Character _target;
        private Character _attacker;
        private float _endAt;
        private float _nextTick;

        public static bool IsTicking { get; set; }

        public static void Apply(Character target, Character attacker)
        {
            if (target == null || target.IsDead() || target == attacker)
            {
                return;
            }

            var ignite = target.GetComponent<BlitzIgnite>();
            if (ignite == null)
            {
                ignite = target.gameObject.AddComponent<BlitzIgnite>();
            }

            ignite._target = target;
            ignite._attacker = attacker;
            ignite._endAt = Time.time + Duration;
            ignite._nextTick = Time.time;
        }

        private void Update()
        {
            if (_target == null || _target.IsDead() || Time.time >= _endAt)
            {
                Destroy(this);
                return;
            }

            if (Time.time >= _nextTick)
            {
                _nextTick += TickInterval;
                Tick();
            }
        }

        private void Tick()
        {
            if (_target == null || _target.IsDead())
            {
                return;
            }

            var hit = new HitData();
            hit.m_damage.m_fire = TickDamage;
            hit.m_point = _target.GetCenterPoint();
            hit.m_dir = Vector3.up;
            hit.m_skill = Skills.SkillType.ElementalMagic;
            if (_attacker != null)
            {
                hit.SetAttacker(_attacker);
            }

            IsTicking = true;
            try
            {
                _target.Damage(hit);
            }
            finally
            {
                IsTicking = false;
            }
        }
    }
}
