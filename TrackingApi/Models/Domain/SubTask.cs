namespace TrackingApi;

public class SubTask
{
    public int SubTaskID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Status { get; set; } // Consider using an enum for allowed statuses
    public int TaskId { get; set; }
    public byte[]? FileUploadSubmission { get; set; } // Optional limit on filename length
    public DateTime? FileUploadDate { get; set; } // Allow null for cases where no file is uploaded
    public byte[]? FileUploadTaskPdf { get; set; }
    public DateTime CreationDate { get; set; } 
    public UserTask UserTask { get; set; }
}
