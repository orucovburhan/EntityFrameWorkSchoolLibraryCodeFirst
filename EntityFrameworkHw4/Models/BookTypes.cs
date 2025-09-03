using EntityFrameworkHw4.Models.Base;

namespace EntityFrameworkHw4.Models;

public class BookTypes:BaseEntity
{
    public string Name { get; set; }
    

    
    public List<Books> Books{get;set;}
    
}