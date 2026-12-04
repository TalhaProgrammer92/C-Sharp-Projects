namespace CPM
{
    public class ActivitiesTable
    {
        public ICollection<Activity> Activities { get; private set; }

        public ActivitiesTable()
        {
            Activities = [];
        }

        public Activity? GetActivity(string name)
        {
            return Activities.FirstOrDefault(a => a.Name == name);
        }

        public void AddActivity(string name, int duration)
        {
            var activity = new Activity(name, duration);
            Activities.Add(activity);
        }

        public void AddActivity(string name, int duration, List<string> predecessorNames)
        {
            var predecessors = predecessorNames
                .Select(name => GetActivity(name))
                .Where(a => a != null)
                .ToList()!;

            var activity = new Activity(name, duration, predecessors!);
            Activities.Add(activity);
        }

        public void DisplayAll()
        {
            foreach (var activity in Activities)
            {
                Console.WriteLine(activity);
            }
        }
    }
}
