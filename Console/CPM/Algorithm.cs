namespace CPM
{
    public static class Algorithm
    {
        public static int CalculateEarliestStartTime(Activity activity) =>
            activity.HasPredecessors ? activity.Predecessors.Max(CalculateEarliestFinishTime) : 0;

        public static int CalculateEarliestFinishTime(Activity activity)
        {
            return CalculateEarliestStartTime(activity) + activity.Duration;
        }

        public static int CalculateLatestFinishTime(Activity activity, int projectDuration) =>
            activity.HasPredecessors
                ? activity.Predecessors.Min(p => CalculateLatestStartTime(p, projectDuration))
                : projectDuration;

        public static int CalculateLatestStartTime(Activity activity, int projectDuration) =>
            CalculateLatestFinishTime(activity, projectDuration) - activity.Duration;
    }
}
