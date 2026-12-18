namespace CollegeDormitory.Models;
public class Application
{
    public int ApplicationID { get; set; }
    public int StudentID { get; set; }
    public DateTime ApplicationDate { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Қаралуда";

    // Өтінішке қосылған қосымша мәліметтер
    public string IINDocument { get; set; } = "";       // Жеке куәлік нөмірі
    public int Course { get; set; }                     // Оқу курсы
    public string RegistrationAddress { get; set; } = ""; // Тіркелген мекенжайы (прописка)
    public string StudentPhone { get; set; } = "";
    public string ParentPhone { get; set; } = "";       // Ата-анасының телефон нөмірі

    public Student? Student { get; set; }
}
