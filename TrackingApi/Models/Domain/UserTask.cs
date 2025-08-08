namespace TrackingApi;

public class UserTask
{
    public int UserTaskId { get; set; }
    public string TaskName { get; set; }
    public string Description { get; set; }
    public long Priority { get; set; } // Consider using an enum for allowed priorities
    public DateTime Deadline { get; set; }
    public string Status { get; set; } // Consider using an enum for allowed statuses
    public int AssignedBy { get; set; } // Foreign key to User table (Mentor)
    public int AssignedTo { get; set; } // Foreign key to User table (Employee)
    public int BatchId { get; set; }
    public string Comments { get; set; }
    public DateTime CreatedAt { get; set; }
    public User AssignedByUser { get; set; }
    public Batch Batches { get; set; }
    public User AssignedToUser { get; internal set; }
    public List<SubTask> SubTasks { get; set; }
    public Feedback Feedback { get; internal set; }
}
