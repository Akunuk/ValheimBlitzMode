using System.Collections.Generic;
using UnityEngine;

namespace XBlitz.Patches
{
    internal class BlitzLavaZone : MonoBehaviour
    {
        public const float Radius = 1.15f;
        public const float Duration = 5f;
        public const float TickInterval = 0.45f;
        public const float TickDamage = 18f;
        public const int MaxZones = 3;

        private static readonly string[] VanillaFx =
        {
            "fx_blobLava_explosion",
            "vfx_BombBlob_explode_lava",
            "BlobLava_explosion",
            "lavabomb_explosion"
        };

        private static readonly List<BlitzLavaZone> Active = new List<BlitzLavaZone>();
        private static readonly Collider[] Hits = new Collider[24];
        private static int _hitMask;

        private Character _attacker;
        private float _endAt;
        private float _nextTick;

        public static void Spawn(Vector3 point, Character attacker)
        {
            if (!TrySnapToGround(ref point))
            {
                Jotunn.Logger.LogInfo($"Blitz lava skipped (air hit) {point}");
                return;
            }

            while (Active.Count >= MaxZones && Active.Count > 0)
            {
                var oldest = Active[0];
                Active.RemoveAt(0);
                if (oldest != null)
                {
                    Object.Destroy(oldest.gameObject);
                }
            }

            var go = new GameObject("BlitzLava");
            go.transform.position = point;
            var zone = go.AddComponent<BlitzLavaZone>();
            zone._attacker = attacker;
            zone._endAt = Time.time + Duration;
            zone._nextTick = Time.time;
            zone.BuildVisual(point);
            Active.Add(zone);
            Jotunn.Logger.LogInfo($"Blitz lava zone ({Active.Count}/{MaxZones}) at {point}");
        }

        public static bool TrySnapToGround(ref Vector3 point)
        {
            float ground = point.y;
            bool found = ZoneSystem.instance != null
                         && ZoneSystem.instance.GetGroundHeight(point, out ground);

            if (!found)
            {
                return true;
            }

            if (point.y > ground + 2.8f)
            {
                return false;
            }

            point.y = ground + 0.08f;
            return true;
        }

        private void BuildVisual(Vector3 point)
        {
            var light = gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.32f, 0.04f);
            light.intensity = 4.5f;
            light.range = 7f;
            light.shadows = LightShadows.None;

            Material lavaMat = null;
            foreach (var name in VanillaFx)
            {
                if (TryAttachVanilla(name, point, out lavaMat))
                {
                    break;
                }
            }

            if (lavaMat != null)
            {
                var disk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                disk.name = "LavaDisk";
                disk.transform.SetParent(transform, false);
                disk.transform.localPosition = Vector3.up * 0.02f;
                disk.transform.localScale = new Vector3(Radius * 2f, 0.04f, Radius * 2f);
                Object.Destroy(disk.GetComponent<Collider>());
                var mesh = disk.GetComponent<MeshRenderer>();
                if (mesh != null)
                {
                    mesh.sharedMaterial = lavaMat;
                }
            }
        }

        private bool TryAttachVanilla(string name, Vector3 point, out Material lavaMat)
        {
            lavaMat = null;
            var prefab = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(name) : null;
            if (prefab == null)
            {
                return false;
            }

            GameObject fx;
            ZNetView.StartGhostInit();
            try
            {
                fx = Object.Instantiate(prefab, point, Quaternion.identity);
            }
            finally
            {
                ZNetView.FinishGhostInit();
            }

            if (fx == null)
            {
                return false;
            }

            fx.name = "BlitzLavaFx_" + name;
            fx.transform.SetParent(transform, true);
            fx.transform.localScale = Vector3.one * 1.8f;

            foreach (var view in fx.GetComponentsInChildren<ZNetView>(true))
            {
                view.enabled = false;
            }

            foreach (var aoe in fx.GetComponentsInChildren<Aoe>(true))
            {
                aoe.enabled = false;
                aoe.m_radius = 0f;
                aoe.m_ttl = 0.01f;
            }

            foreach (var timed in fx.GetComponentsInChildren<TimedDestruction>(true))
            {
                timed.enabled = false;
                timed.CancelInvoke();
            }

            foreach (var body in fx.GetComponentsInChildren<Rigidbody>(true))
            {
                body.isKinematic = true;
                body.detectCollisions = false;
            }

            int particles = 0;
            foreach (var ps in fx.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = ps.main;
                main.loop = true;
                main.playOnAwake = true;
                main.maxParticles = Mathf.Min(main.maxParticles, 48);
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                var emission = ps.emission;
                emission.enabled = true;
                ps.Play(true);
                particles++;

                var renderer = ps.GetComponent<ParticleSystemRenderer>();
                if (lavaMat == null && renderer != null && renderer.sharedMaterial != null)
                {
                    lavaMat = renderer.sharedMaterial;
                }
            }

            Jotunn.Logger.LogInfo($"Blitz lava visual {name} particles={particles}");
            return particles > 0;
        }

        private void Update()
        {
            if (Time.time >= _endAt)
            {
                Destroy(gameObject);
                return;
            }

            if (Time.time < _nextTick)
            {
                return;
            }

            _nextTick = Time.time + TickInterval;
            BurnTick();
        }

        private void BurnTick()
        {
            if (_hitMask == 0)
            {
                _hitMask = LayerMask.GetMask(
                    "Default",
                    "static_solid",
                    "Default_small",
                    "piece",
                    "terrain",
                    "character",
                    "character_net",
                    "character_noenv",
                    "vehicle");
            }

            int count = Physics.OverlapSphereNonAlloc(transform.position, Radius, Hits, _hitMask);
            var seen = new HashSet<int>();
            for (int i = 0; i < count; i++)
            {
                var col = Hits[i];
                if (col == null)
                {
                    continue;
                }

                var character = col.GetComponentInParent<Character>();
                if (character != null && !character.IsDead())
                {
                    int id = character.GetInstanceID();
                    if (seen.Add(id))
                    {
                        ApplyHit(character, character.transform.position);
                        character.AddFireDamage(TickDamage, 0);
                    }

                    continue;
                }

                var wear = col.GetComponentInParent<WearNTear>();
                if (wear != null && seen.Add(wear.GetInstanceID()))
                {
                    ApplyHit(wear, wear.transform.position);
                }
            }
        }

        private void ApplyHit(IDestructible target, Vector3 at)
        {
            var hit = new HitData();
            hit.m_damage.m_fire = TickDamage;
            hit.m_point = at;
            hit.m_dir = Vector3.up;
            hit.m_skill = Skills.SkillType.ElementalMagic;
            hit.m_hitType = HitData.HitType.AshlandsLava;
            if (_attacker != null)
            {
                hit.SetAttacker(_attacker);
            }

            target.Damage(hit);
        }

        private void OnDestroy()
        {
            Active.Remove(this);
        }
    }

    internal class BlitzLavaDropped : MonoBehaviour
    {
    }
}
