using LibraryManagementSystem.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace LibraryManagementSystem
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            System.Data.Entity.Database.SetInitializer<AppDbContext>(null);

            //// runs only 1 time
            //SeedRolesAndAdmin();
        }

        //private void SeedRolesAndAdmin()
        //{
        //    try
        //    {
        //        var db = new AppDbContext();
        //        var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db));
        //        var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));

        //        // create roles
        //        foreach (var roleName in new[] { "Administrator", "Librarian", "Reader" })
        //        {
        //            if (!roleManager.RoleExists(roleName))
        //            {
        //                var result = roleManager.Create(new IdentityRole(roleName));
        //                System.Diagnostics.Debug.WriteLine($"role '{roleName}' created: {result.Succeeded}");
        //                if (!result.Succeeded)
        //                    foreach (var err in result.Errors) System.Diagnostics.Debug.WriteLine($"  error: {err}");
        //            }
        //        }

        //        // create admin user
        //        var adminEmail = "admin@library.com";
        //        var admin = userManager.FindByEmail(adminEmail);
        //        if (admin == null)
        //        {
        //            admin = new ApplicationUser { UserName = "admin", Email = adminEmail, EmailConfirmed = true };
        //            var result = userManager.Create(admin, "Admin123!");
        //            System.Diagnostics.Debug.WriteLine($"admin user created: {result.Succeeded}");
        //            if (!result.Succeeded)
        //                foreach (var err in result.Errors) System.Diagnostics.Debug.WriteLine($"  error: {err}");

        //            if (result.Succeeded)
        //            {
        //                var roleResult = userManager.AddToRole(admin.Id, "Administrator");
        //                System.Diagnostics.Debug.WriteLine($"admin added to role: {roleResult.Succeeded}");
        //                if (!roleResult.Succeeded)
        //                    foreach (var err in roleResult.Errors) System.Diagnostics.Debug.WriteLine($"  error: {err}");
        //            }
        //        }

        //        db.SaveChanges(); // ensure everything is persisted
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"seed error: {ex.Message}");
        //        if (ex.InnerException != null)
        //            System.Diagnostics.Debug.WriteLine($"inner: {ex.InnerException.Message}");
        //    }
        //}
    }
}
