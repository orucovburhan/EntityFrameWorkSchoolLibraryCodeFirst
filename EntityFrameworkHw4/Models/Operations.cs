namespace EntityFrameworkHw4.Models;

public class Operations
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    
    public List<Students> Students { get; set; }
    public List<Books> Books { get; set; }

}