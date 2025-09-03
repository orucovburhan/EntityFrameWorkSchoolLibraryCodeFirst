using EntityFrameworkHw4.Models.Base;

namespace EntityFrameworkHw4.Models;

public class Books: BaseEntity
{
    public string Name { get; set; }
    public int PageCount { get; set; }

    public int AuthorId { get; set; }
    
    public int BookTypeId { get; set; }

    
    
    public Authors Author { get; set; }
    public BookTypes BookType { get; set; }
    
    

}