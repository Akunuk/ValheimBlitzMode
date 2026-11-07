namespace XBlitz.Draft
{
    internal sealed class PowerDef
    {
        public string Id { get; }
        public string PathId { get; }
        public string Title { get; }
        public string Description { get; }
        public bool IsPath { get; }

        public PowerDef(string id, string pathId, string title, string description, bool isPath)
        {
            Id = id;
            PathId = pathId;
            Title = title;
            Description = description;
            IsPath = isPath;
        }
    }
}
