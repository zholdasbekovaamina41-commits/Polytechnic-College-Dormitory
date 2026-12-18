namespace CollegeDormitory.Models;
public class Student
{
    public int StudentID { get; set; }
    public string FullName { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string Specialty { get; set; } = "";
    public int Course { get; set; }
    public string Phone { get; set; } = "";
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}
