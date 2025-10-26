namespace SmartScheduler.Scheduling
{
    /// <summary>
    /// Represents the JSON payload for a scheduling request.
    /// Matches the "Input Example" from the PDF.
    /// </summary>
    public class ScheduleRequest
    {
        public List<TaskInput> Tasks { get; set; } = new List<TaskInput>();
    }

    /// <summary>
    /// Represents a single task within the scheduling request.
    /// </summary>
    public class TaskInput
    {
        public string Title { get; set; } = string.Empty;
        public int EstimatedHours { get; set; }
        public string DueDate { get; set; } = string.Empty; // Keep as string for simple JSON parsing
        public List<string> Dependencies { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents the JSON payload for a successful scheduling response.
    /// Matches the "Output Example" from the PDF.
    /// </summary>
    public class ScheduleResponse
    {
        public List<string> RecommendedOrder { get; set; }
        
        public ScheduleResponse(List<string> recommendedOrder)
        {
            RecommendedOrder = recommendedOrder;
        }
    }

    /// <summary>
    /// Represents a JSON payload for a known error (e.g., cyclic dependency).
    /// </summary>
    public class ScheduleErrorResponse
    {
        public string Error { get; set; }

        public ScheduleErrorResponse(string error)
        {
            Error = error;
        }
    }
}
