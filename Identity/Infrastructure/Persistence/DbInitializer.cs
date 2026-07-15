using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;

namespace Identity.Infrastructure.Persistence
{
    public class DbInitializer : IDbInitializer
    {
        private readonly IdentityDBcontext _dBcontext;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DbInitializer> _logger;

        public DbInitializer(IdentityDBcontext dBcontext,
            RoleManager<ApplicationRole> roleManager
            ,UserManager<ApplicationUser> userManager
            ,ILogger<DbInitializer> logger)
        {
            _dBcontext = dBcontext;
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        private void CheckRole(string role,Guid id,string description)
        {
            if (!_roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
            {
                var createRole = new ApplicationRole(role, tenantId: id, description);

                _roleManager.CreateAsync(createRole).GetAwaiter().GetResult();
            }
        }

        public void Initialize()
        {
           
            try
            {
                if (_dBcontext.Database.GetPendingMigrations().Any())
                {
                    _dBcontext.Database.Migrate();
                }

                var GuidForSuperAdmin = Guid.NewGuid();


                CheckRole(Roles.SuperAdmin, GuidForSuperAdmin,$"{Roles.SuperAdmin} Role");
                CheckRole(Roles.Admin, GuidForSuperAdmin, $"{Roles.Admin} Role");
                CheckRole(Roles.Manager, GuidForSuperAdmin, $"{Roles.Manager} Role");
                CheckRole(Roles.HR, GuidForSuperAdmin, $"{Roles.HR} Role");
                CheckRole(Roles.Employee, GuidForSuperAdmin, $"{Roles.Employee} Role");

                var user = _userManager.FindByEmailAsync("SuperAdmin@gmail.com").GetAwaiter().GetResult();
                if (user == null)
                {
                     user = new ApplicationUser("Super","Super", "Admin", "SuperAdmin@gmail.com", "SuperAdmin", GuidForSuperAdmin);

                     var result= _userManager.CreateAsync(user, "Admin123#").GetAwaiter().GetResult();

                    if(result.Succeeded)
                        _userManager.AddToRoleAsync(user, Roles.SuperAdmin).GetAwaiter().GetResult();
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex,"Error during DB initialization");
            }

        }
    }
}
