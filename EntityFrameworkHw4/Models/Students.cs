using System.Security.AccessControl;
using EntityFrameworkHw4.Models.Base;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFrameworkHw4.Models;

public class Students:BaseEntity
{
    public string Firstnname { get; set; }
    public string Lastname { get; set; }
    public string SchoolNumber { get; set; }
    public bool Gender { get; set; }
    public DateTime Birthday { get; set; }
    public string PhoneNumber { get; set; }
    

    
}