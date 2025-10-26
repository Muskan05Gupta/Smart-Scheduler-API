namespace SmartScheduler.Scheduling
{
    /// <summary>
    /// Defines the contract for the scheduling service.
    /// </summary>
    public interface ISchedulingService
    {
        /// <summary>
        /// Generates a recommended task order based on dependencies, due date, and estimated hours.
        /// </summary>
        /// <param name="tasks">The list of tasks to schedule.</param>
        /// <returns>A list of task titles in a valid, prioritized order.</returns>
        /// <exception cref="InvalidOperationException">Thrown if a cyclic dependency is detected.</exception>
        List<string> GenerateSchedule(List<TaskInput> tasks);
    }

    /// <summary>
    /// Implements the scheduling logic using a prioritized Topological Sort (Kahn's Algorithm).
    /// It prioritizes tasks by DueDate, then by EstimatedHours.
    /// </summary>
    public class SchedulingService : ISchedulingService
    {
        public List<string> GenerateSchedule(List<TaskInput> tasks)
        {
            // 1. Build Adjacency List, In-Degree Map, and a title-to-task lookup
            var adj = new Dictionary<string, List<string>>();
            var inDegree = new Dictionary<string, int>();
            var taskMap = new Dictionary<string, TaskInput>();

            // Initialize dictionaries for all known tasks
            foreach (var task in tasks)
            {
                if (taskMap.ContainsKey(task.Title))
                {
                    continue; // Ignore duplicate task titles
                }
                adj[task.Title] = new List<string>();
                inDegree[task.Title] = 0;
                taskMap[task.Title] = task;
            }

            // Populate the graph and in-degree counts based on dependencies
            foreach (var task in taskMap.Values)
            {
                foreach (var depTitle in task.Dependencies)
                {
                    if (taskMap.ContainsKey(depTitle))
                    {
                        adj[depTitle].Add(task.Title);
                        inDegree[task.Title]++;
                    }
                }
            }

            // 2. Initialize the Priority Queue
            // Use our custom comparer to prioritize tasks
            var priorityQueue = new PriorityQueue<TaskInput, TaskInput>(new TaskPriorityComparer());

            // Find all tasks with no dependencies (in-degree of 0)
            foreach (var taskTitle in inDegree.Keys)
            {
                if (inDegree[taskTitle] == 0)
                {
                    priorityQueue.Enqueue(taskMap[taskTitle], taskMap[taskTitle]);
                }
            }

            // 3. Process the Queue
            var sortedOrder = new List<string>();
            while (priorityQueue.TryDequeue(out var currentTask, out _))
            {
                sortedOrder.Add(currentTask.Title);

                foreach (var neighborTaskTitle in adj[currentTask.Title])
                {
                    inDegree[neighborTaskTitle]--;

                    if (inDegree[neighborTaskTitle] == 0)
                    {
                        var neighborTask = taskMap[neighborTaskTitle];
                        priorityQueue.Enqueue(neighborTask, neighborTask);
                    }
                }
            }

            // 4. Check for Cycles
            if (sortedOrder.Count != taskMap.Count)
            {
                throw new InvalidOperationException("A cyclic dependency was detected. A valid schedule cannot be created.");
            }

            // 5. Return the Result
            return sortedOrder;
        }

        /// <summary>
        /// Custom comparer for the PriorityQueue.
        /// Priority 1: Earliest Due Date (ascending).
        /// Priority 2: Fewest Estimated Hours (ascending).
        /// </summary>
        private class TaskPriorityComparer : IComparer<TaskInput>
        {
            public int Compare(TaskInput? x, TaskInput? y)
            {
                if (x == null || y == null) return 0;

                // Try to parse dates. Invalid dates are sorted to the end.
                bool xHasDate = DateTime.TryParse(x.DueDate, out var xDate);
                bool yHasDate = DateTime.TryParse(y.DueDate, out var yDate);

                if (xHasDate && yHasDate)
                {
                    int dateCompare = xDate.CompareTo(yDate);
                    if (dateCompare != 0) return dateCompare; // Sort by date
                }
                else if (xHasDate) return -1; // X has date, Y does not. X comes first.
                else if (yHasDate) return 1;  // Y has date, X does not. Y comes first.

                // Dates are equal or both invalid, so compare by estimated hours
                int hourCompare = x.EstimatedHours.CompareTo(y.EstimatedHours);
                if (hourCompare != 0) return hourCompare; // Sort by hours

                // If still equal, sort by title to maintain a stable order
                return string.Compare(x.Title, y.Title, StringComparison.Ordinal);
            }
        }
    }
}
