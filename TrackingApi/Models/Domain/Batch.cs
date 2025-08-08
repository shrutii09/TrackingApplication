namespace TrackingApi;

public class Batch
{
    public int BatchId { get; set; } // PK
    public string BatchName { get; set; }
    public User Mentor { get; set; } // nav property for employees
    public int MentorId { get; set; }
    public List<User>? Employees { get; set; }
    public string Domain { get; set; }
    public string Description { get; set; }
    public byte[]? AttendanceExcel { get; set; }
    public byte[]? EmployeeInfoExcel { get; set; }
    public List<UserTask> UserTask { get; set; }
}
