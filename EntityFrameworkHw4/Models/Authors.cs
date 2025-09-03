using EntityFrameworkHw4.Models.Base;

namespace EntityFrameworkHw4.Models;

public class Authors:BaseEntity
{
    public string Firstnname { get; set; }
    public string Lastname { get; set; }
    
    public int BookId { get; set; }

    public List<Books> Books{get;set;}

}