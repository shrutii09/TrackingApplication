namespace TrackingApi;

public class Rating
{
    public long RatingId { get; set; }
    public int RatedBy { get; set; } // Fk
    public int RatedTo { get; set; } // Fk
    public int SubTaskId { get; set; } // Fk
    public long RatingValue { get; set; }
    public string Comments { get; set; }
    public int FeedBackId { get; set; } // Fk (change name to FeedbackId for consistency)
    public Feedback Feedback { get; internal set; }
    public SubTask SubTask { get; set; }
    public User RatedByUser { get; set; }
    public User RatedToUser { get; set; }
}
