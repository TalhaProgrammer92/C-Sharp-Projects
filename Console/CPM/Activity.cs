namespace CPM
{
    public sealed class Activity
    {
        public readonly string Name;
        public readonly int Duration;
        public readonly ICollection<Activity> Predecessors;

        public bool HasPredecessors => Predecessors.Count > 0;

        public Activity(string name, int duration)
        {
            Name = name;
            Duration = duration;
            Predecessors = [];
        }

        public Activity(string name, int duration, List<Activity> predecessors)
        {
            Name = name;
            Duration = duration;
            Predecessors = predecessors;
        }

        public override string ToString()
        {
            return HasPredecessors
                ? $"{Name} ({Duration}) - ["
                    + String.Join(", ", Predecessors.Select(p => p.Name))
                    + "]"
                : $"{Name} ({Duration})";
        }
    }
}
