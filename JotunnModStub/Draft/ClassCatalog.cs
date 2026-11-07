using System.Collections.Generic;
using System.Linq;

namespace XBlitz.Draft
{
    internal static class ClassCatalog
    {
        public static readonly ClassDef[] All =
        {
            new ClassDef(
                "warrior_1h",
                "Warrior (1H)",
                "Bronze sword, wood shield, 3 cooked meat.",
                BuildId.Melee,
                WeaponGrip.OneHand,
                0f,
                0f,
                new StarterKit("SwordBronze", ("CookedMeat", 3), ("ShieldWood", 1)),
                Skills.SkillType.Swords,
                Skills.SkillType.Clubs),
            new ClassDef(
                "warrior_2h",
                "Warrior (2H)",
                "Bronze atgeir, 3 cooked meat.",
                BuildId.Melee,
                WeaponGrip.TwoHand,
                0f,
                0f,
                new StarterKit("AtgeirBronze", ("CookedMeat", 3)),
                Skills.SkillType.Swords,
                Skills.SkillType.Polearms),
            new ClassDef(
                "berserker",
                "Berserker",
                "Bronze axe, 3 blood pudding.",
                BuildId.Melee,
                WeaponGrip.Axe,
                0f,
                0f,
                new StarterKit("AxeBronze", ("BloodPudding", 3)),
                Skills.SkillType.Axes),
            new ClassDef(
                "scout_melee",
                "Scout",
                "Flint knife, 3 honey. Stealth and speed.",
                BuildId.Melee,
                WeaponGrip.Light,
                0.12f,
                0.20f,
                new StarterKit("KnifeFlint", ("Honey", 3)),
                Skills.SkillType.Knives),
            new ClassDef(
                "scout_ranged",
                "Scout",
                "Finewood bow, wood arrows, 3 honey.",
                BuildId.Ranged,
                WeaponGrip.Light,
                0.12f,
                0.20f,
                new StarterKit("BowFineWood", ("Honey", 3), ("ArrowWood", 20)),
                Skills.SkillType.Bows,
                Skills.SkillType.Crossbows),
            new ClassDef(
                "mage_elemental",
                "Mage (Elemental)",
                "Staff of Embers. 3 salad, 3 misthare supreme, 3 piquant pie.",
                BuildId.Ranged,
                WeaponGrip.Any,
                0f,
                0f,
                new StarterKit(
                    "StaffFireball",
                    ("Salad", 3),
                    ("MisthareSupreme", 3),
                    ("PiquantPie", 3)),
                Skills.SkillType.ElementalMagic),
            new ClassDef(
                "mage_blood",
                "Mage (Blood)",
                "Dead Raiser. 3 salad, 3 misthare supreme, 3 piquant pie.",
                BuildId.Ranged,
                WeaponGrip.Any,
                0f,
                0f,
                new StarterKit(
                    "StaffSkeleton",
                    ("Salad", 3),
                    ("MisthareSupreme", 3),
                    ("PiquantPie", 3)),
                Skills.SkillType.BloodMagic)
        };

        public static ClassDef Get(string id)
        {
            return All.FirstOrDefault(c => c.Id == id);
        }

        public static List<ClassDef> RollOffer(BuildId lane, int count)
        {
            var bag = All.Where(c => c.Lane == lane).ToList();
            var offer = new List<ClassDef>(count);
            while (offer.Count < count && bag.Count > 0)
            {
                int i = UnityEngine.Random.Range(0, bag.Count);
                offer.Add(bag[i]);
                bag.RemoveAt(i);
            }

            return offer;
        }
    }

    internal enum BuildId
    {
        None = 0,
        Melee = 1,
        Ranged = 2
    }
}
