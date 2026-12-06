using Microsoft.AspNetCore.Identity;
namespace Week6.Models;
public class ApplicationUser : IdentityUser { public string FirstName {get;set;} = ""; public string LastName {get;set;} = ""; }
