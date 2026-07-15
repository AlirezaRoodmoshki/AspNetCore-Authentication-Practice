using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationPractice.Web.Data
{
    public class ApplicationContext(DbContextOptions options) : IdentityDbContext<ApplicationUser>(options);
}