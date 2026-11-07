namespace XBlitz.Draft
{
    internal enum WeaponGrip
    {
        Any,
        OneHand,
        TwoHand,
        Axe,
        Light
    }

    internal sealed class ClassDef
    {
        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        public BuildId Lane { get; }
        public WeaponGrip Grip { get; }
        public Skills.SkillType[] FavoredSkills { get; }
        public float MoveSpeedBonus { get; }
        public float SneakBonus { get; }
        public StarterKit Kit { get; }

        public ClassDef(
            string id,
            string title,
            string description,
            BuildId lane,
            WeaponGrip grip,
            float moveSpeedBonus,
            float sneakBonus,
            StarterKit kit,
            params Skills.SkillType[] favoredSkills)
        {
            Id = id;
            Title = title;
            Description = description;
            Lane = lane;
            Grip = grip;
            MoveSpeedBonus = moveSpeedBonus;
            SneakBonus = sneakBonus;
            Kit = kit;
            FavoredSkills = favoredSkills;
        }
    }
}
