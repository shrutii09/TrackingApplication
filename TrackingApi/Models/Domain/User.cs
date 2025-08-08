namespace TrackingApi;

public class User
{
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Role { get; set; } // Consider using an enum for allowed roles
    public string Domain { get; set; }
    public string JobTitle { get; set; }
    public string Location { get; set; }
    public string Phone { get; set; }
    public bool? IsCr { get; set; }
    public List<Batch>? Batches { get; set; } = null; 
    public string Gender { get; set; }
    public DateTime DateOfJoining { get; set; }
    public string CapgeminiEmail { get; set; }
    public string? Grade { get; set; }
    public double TotalAverageRatingStatus { get; set; } = 0; 
    public string? PersonalEmail { get; set; }
    public string? EarlierMentorName { get; set; }
    public string? FinalMentorName { get; set; }
    public double? AttendanceCount { get; set; } = 0;
    public List<DailyUpdate>? DailyUpdates { get; set; } = null;

    


}

// public class Jwt
// {
//     public string key { get; set; }
//     public string Issuer { get; set; }
//     public string Audience { get; set; }
//     public string Subject { get; set; }
// }


