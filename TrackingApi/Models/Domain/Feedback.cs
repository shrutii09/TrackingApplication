namespace TrackingApi;

public class Feedback
{
    public int FeedbackId { get; set; }
    public int TaskId { get; set; }
    public string TotalAverageRating { get; set; } // Consider adjusting range if needed
    public string Comments { get; set; }
    public int UserId { get; set; }
    public UserTask UserTask { get; set; }
    public User User { get; set; }
    public List<Rating> Ratings { get; set; }
}
