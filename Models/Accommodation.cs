namespace CollegeDormitory.Models;
public class Accommodation
{
    public int AccommodationID { get; set; }
    public int StudentID { get; set; }
    public int RoomID { get; set; }
    public DateTime CheckInDate { get; set; } = DateTime.Today;
    public DateTime? CheckOutDate { get; set; }
    public string Status { get; set; } = "Орналастырылды";
    public Student? Student { get; set; }
    public Room? Room { get; set; }
}
