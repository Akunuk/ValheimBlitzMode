using System.Collections.Generic;
using System.Linq;

namespace XBlitz.Draft
{
    internal static class PowerCatalog
    {
        public static readonly PowerDef[] All =
        {
            new PowerDef(
                "fire_split",
                "fire_split",
                "Split Fireball",
                "Cast a fireball. Click again while it flies to split it into two.",
                true),
            new PowerDef(
                "fire_fracture",
                "fire_fracture",
                "Fracture",
                "Fireball shatters on impact into exploding boulders. Staff of Fracturing.",
                true),
            new PowerDef(
                "fire_meteor",
                "fire_meteor",
                "Meteor",
                "A small meteor drops from the sky on your aim point. Size cards grow it.",
                true),
            new PowerDef(
                "fire_split_4",
                "fire_split",
                "Split 4",
                "Click again and the fireball splits into 4.",
                false),
            new PowerDef(
                "fire_split_8",
                "fire_split",
                "Split 8",
                "Click again and the fireball splits into 8.",
                false),
            new PowerDef(
                "fire_split_ignite",
                "fire_split",
                "Ignite",
                "Fireballs ignite for 3 seconds, 10 fire damage per tick.",
                false),
            new PowerDef(
                "fire_fracture_ignite",
                "fire_fracture",
                "Ignite",
                "Shards ignite for 3 seconds, 10 fire damage per tick.",
                false),
            new PowerDef(
                "fire_fracture_crit",
                "fire_fracture",
                "Crit",
                "Fracture impacts can critically strike.",
                false),
            new PowerDef(
                "fire_fracture_volley",
                "fire_fracture",
                "More Shards",
                "The fireball breaks into a wider boulder volley.",
                false),
            new PowerDef(
                "fire_meteor_size",
                "fire_meteor",
                "Bigger Meteor",
                "Offered every even skill. Each pick grows the meteor exponentially.",
                false),
            new PowerDef(
                "fire_meteor_crit",
                "fire_meteor",
                "Meteor Crit",
                "Meteors can critically strike.",
                false),
            new PowerDef(
                "fire_meteor_lava",
                "fire_meteor",
                "Lava Pool",
                "On landing, leave a 1m burning lava pool.",
                false),
            new PowerDef(
                "fire_meteor_split",
                "fire_meteor",
                "Meteor Split",
                "On landing, the meteor splits into 2 fireballs.",
                false)
        };

        public static PowerDef Get(string id)
        {
            return All.FirstOrDefault(p => p.Id == id);
        }

        public static List<PowerDef> PathsForClass(string classId)
        {
            if (classId == "mage_elemental")
            {
                return All.Where(p => p.IsPath).ToList();
            }

            return new List<PowerDef>();
        }

        public static List<PowerDef> RollUpgrades(string pathId, ICollection<string> owned, int count)
        {
            var bag = All.Where(p => !p.IsPath && p.PathId == pathId && !owned.Contains(p.Id)).ToList();
            var offer = new List<PowerDef>(count);
            while (offer.Count < count && bag.Count > 0)
            {
                int i = UnityEngine.Random.Range(0, bag.Count);
                offer.Add(bag[i]);
                bag.RemoveAt(i);
            }

            return offer;
        }

        public static List<PowerDef> RollMeteorOffer(Player player)
        {
            int rank = LoadoutStore.GetMeteorSize(player);
            float next = LoadoutStore.MeteorScale(rank + 1);
            var offer = new List<PowerDef>
            {
                new PowerDef(
                    "fire_meteor_size",
                    "fire_meteor",
                    $"Bigger Meteor ({rank} → {rank + 1})",
                    $"Grow size to about {next:0.0}×. Comes back every even skill.",
                    false)
            };

            bool demo = XBlitzPlugin.DemoEveryLevel != null && XBlitzPlugin.DemoEveryLevel.Value;
            var bagIds = demo
                ? new[] { "fire_meteor_lava", "fire_meteor_split" }
                : new[] { "fire_meteor_crit", "fire_meteor_lava", "fire_meteor_split" };

            var bag = new List<PowerDef>();
            foreach (var id in bagIds)
            {
                var def = Get(id);
                if (def != null)
                {
                    bag.Add(def);
                }
            }

            if (demo)
            {
                offer.AddRange(bag);
                return offer;
            }

            while (offer.Count < 3 && bag.Count > 0)
            {
                int i = UnityEngine.Random.Range(0, bag.Count);
                offer.Add(bag[i]);
                bag.RemoveAt(i);
            }

            return offer;
        }
    }
}
