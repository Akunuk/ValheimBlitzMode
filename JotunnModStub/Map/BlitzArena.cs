using UnityEngine;

namespace XBlitz.Map
{
    internal static class BlitzArena
    {
        public const float HalfLength = 150f;
        public const float HalfWidth = 20f;
        public const float DeckY = 50f;
        public const float OceanFloor = 22f;
        public const float BaseDepth = 30f;
        public const float BaseStart = HalfLength - BaseDepth;
        public const float TowerCenter = 88f;
        public const float OutpostRadius = 14f;
        public const float SwampLength = 40f;
        public const float SwampOuter = TowerCenter - OutpostRadius;
        public const float SwampInner = SwampOuter - SwampLength;
        public const float HallHalfZ = 18f;
        public const float WallStep = 2f;
        public const float WallHeight = 2f;
        public const int HallStories = 2;
        public const int TowerStories = 6;
        public const float TowerHalf = 5f;
        public const float FallResetY = DeckY - 8f;

        public const float PlainsPad = 6f;
        public const float GrassLength = 12f;
        public const float GrassOuter = BaseStart - PlainsPad;
        public const float GrassInner = GrassOuter - GrassLength;
        public const float HengeAbsX = GrassInner + 10f;
        public const float HengeZ = 8f;
        public const float RockAbsX = GrassInner + 6f;

        public static readonly Vector3 BlueSpawn = new Vector3(
            -(BaseStart + HalfLength) * 0.5f,
            DeckY + 1.5f,
            0f);

        public static readonly Vector3 RedSpawn = new Vector3(
            (BaseStart + HalfLength) * 0.5f,
            DeckY + 1.5f,
            0f);

        public static float DoorX(float sign)
        {
            return sign * BaseStart;
        }

        public static float BackX(float sign)
        {
            return sign * HalfLength;
        }

        public static bool OnIsland(float x, float z)
        {
            return Mathf.Abs(x) <= HalfLength + 0.5f && Mathf.Abs(z) <= HalfWidth + 1.5f;
        }

        public static bool InBase(float x, float z)
        {
            return Mathf.Abs(x) >= BaseStart
                   && Mathf.Abs(x) <= HalfLength
                   && Mathf.Abs(z) <= HallHalfZ;
        }

        public static bool InGrass(float x, float z)
        {
            float a = Mathf.Abs(x);
            return a >= GrassInner && a <= GrassOuter && Mathf.Abs(z) <= HalfWidth;
        }

        public static bool InSwamp(float x, float z)
        {
            float a = Mathf.Abs(x);
            return a >= SwampInner && a <= SwampOuter && Mathf.Abs(z) <= HalfWidth;
        }

        public static bool IsLaneBiome(float x, float z)
        {
            return Mathf.Abs(x) <= HalfLength + 1f && Mathf.Abs(z) <= HalfWidth + 2f;
        }

        public static Heightmap.Biome LaneBiome(float x, float z)
        {
            if (!IsLaneBiome(x, z))
            {
                return Heightmap.Biome.Ocean;
            }

            if (InBase(x, z))
            {
                return Heightmap.Biome.Meadows;
            }

            if (InSwamp(x, z))
            {
                return Heightmap.Biome.Swamp;
            }

            return Heightmap.Biome.Plains;
        }

        public static bool InCleanup(float x, float z)
        {
            return Mathf.Abs(x) <= 500f && Mathf.Abs(z) <= 120f;
        }

        public static float Height(float x, float z)
        {
            if (Mathf.Abs(x) <= HalfLength && Mathf.Abs(z) <= HalfWidth)
            {
                return DeckY;
            }

            return OceanFloor;
        }

        public static Vector3 NearestSpawn(Vector3 pos)
        {
            return pos.x >= 0f ? RedSpawn : BlueSpawn;
        }

        public static void Confine(Player player)
        {
            if (player == null || !player.IsOwner() || player.IsDead() || player.IsTeleporting())
            {
                return;
            }

            Vector3 pos = player.transform.position;
            bool nearLane = Mathf.Abs(pos.x) <= HalfLength + 25f && Mathf.Abs(pos.z) <= HalfWidth + 40f;
            if (nearLane)
            {
                bool dropped = pos.y < DeckY - 4f || pos.y > DeckY + 40f;
                if (dropped)
                {
                    pos.x = Mathf.Clamp(pos.x, -HalfLength + 2f, HalfLength - 2f);
                    pos.z = Mathf.Clamp(pos.z, -HalfWidth + 1f, HalfWidth - 1f);
                    pos.y = DeckY + 1.4f;
                    player.transform.position = pos;
                    if (player.m_body != null)
                    {
                        player.m_body.velocity = Vector3.zero;
                    }

                    return;
                }

                if (Mathf.Abs(pos.z) > HalfWidth)
                {
                    pos.z = Mathf.Clamp(pos.z, -HalfWidth + 0.2f, HalfWidth - 0.2f);
                    player.transform.position = pos;
                    if (player.m_body != null)
                    {
                        var v = player.m_body.velocity;
                        player.m_body.velocity = new Vector3(v.x, v.y, 0f);
                    }
                }

                return;
            }

            player.TeleportTo(NearestSpawn(pos), Quaternion.identity, true);
        }
    }
}
