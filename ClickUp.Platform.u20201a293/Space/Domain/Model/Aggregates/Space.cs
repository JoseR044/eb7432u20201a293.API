using ClickUp.Platform.u20201a293.Space.Domain.Model.Enums;

namespace ClickUp.Platform.u20201a293.Space.Domain.Model.Aggregates;

    public class Space
    {
        public int Id { get; private set; }
        public int WorkSpaceId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public EState State { get; private set; }
        public string ColorTag { get; private set; } = string.Empty;

        protected Space() {}

        public Space(int workSpaceId, string name, EState state, string colorTag)
        {
            WorkSpaceId = workSpaceId;
            Name = name;
            State = state;
            ColorTag = colorTag;
        }

        public void UpdateName(string newName)
        {
            if (!string.IsNullOrWhiteSpace(newName) && newName != Name)
                Name = newName;
        }
    }
