using Microsoft.AspNetCore.Mvc;
using Assignment007.Models;
using Microsoft.EntityFrameworkCore;
using Assignment007.Data;
using System.Linq;

namespace Assignment007.Controllers
{
    public class UserController : Controller
    {
        private readonly UserDbContext userDbContext;
        private static double totalBudget = 1_000_000;
        private static double BusinessBudget = 0;
        private static double ITBudget = 0;
        

        public UserController(UserDbContext userDbContext)
        {
            this.userDbContext = userDbContext;
        }

        public async Task<IActionResult> Index()
        {
            var users = await userDbContext.Users.ToListAsync();
            return View(users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserModel user)
        {
            if (ModelState.IsValid)
            
                if (user.Department == "IT" && ITBudget + user.Salary <= 500000 && ITBudget + BusinessBudget + user.Salary <= totalBudget)
                {
                    await userDbContext.Users.AddAsync(user);
                    await userDbContext.SaveChangesAsync();
                    ITBudget += user.Salary;
                    return RedirectToAction("Index");
                }
                else if (user.Department == "Finance" && BusinessBudget + user.Salary <= 500000 && BusinessBudget + ITBudget + user.Salary <= totalBudget)
                { 
                    await userDbContext.Users.AddAsync(user);
                    await userDbContext.SaveChangesAsync();
                    BusinessBudget += user.Salary;
                    return RedirectToAction("Index");
                }
            
            return View(user);

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await userDbContext.Users.FirstOrDefaultAsync(x => x.ID == id);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string editChoice)
        {
            if (string.IsNullOrEmpty(editChoice))
            {
                var user = userDbContext.Users.FirstOrDefault(u => u.ID == id);
                return View("Edit", user);
            }
            if (editChoice == "Salary")
                return RedirectToAction("EditSalary", new { Id = id });
            else if (editChoice == "YearsOfExperience")
                return RedirectToAction("EditYearsOfExperience", new { Id = id });

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task <IActionResult> EditSalary(int id)
        {
            var existingUser = userDbContext.Users.FirstOrDefault(u => u.ID == id);
            if (existingUser == null)
            {
                return NotFound();
            }

            return View(existingUser);
        }
        [HttpPost]
        public async Task <IActionResult> EditSalary(int id, double Salary)
        {
            var existingUser = userDbContext.Users.FirstOrDefault(u => u.ID == id);
            if (existingUser == null)
            {
                return NotFound();
            }
            existingUser.Salary = Salary;
            await userDbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task <IActionResult> EditYearsOfExperience(int Id)
        {

            var existingUser = userDbContext.Users.FirstOrDefault(u => u.ID == Id);
            if (existingUser == null)
            {
                return NotFound();
            }
            return View(existingUser);
        }

        [HttpPost]
        public async Task <IActionResult> EditYearsOfExperience(int id, int YearsOfExperience)
        {
            var existingUser = userDbContext.Users.FirstOrDefault(u => u.ID == id);
            if (existingUser == null)
            {
                return NotFound();
            }

            existingUser.YearsOfExperience = YearsOfExperience;
            await userDbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ITUsers()
        {
            var ITUsers = await userDbContext.Users
                .Where(u => u.Department == "IT")
                .ToListAsync();
            return View(ITUsers);
        }

        public async Task<IActionResult> BusinessUsers()
        {
            var BusinessUsers = await userDbContext.Users
                .Where(u=>u.Department == "Finance")
                .ToListAsync();
            return View(BusinessUsers);

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await userDbContext.Users.FirstOrDefaultAsync(x => x.ID == id);
            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel deletedUser, string delReason)
        {
            if (string.IsNullOrWhiteSpace(delReason)) {
                return View(deletedUser);
            }
            var user = await userDbContext.Users.FindAsync(deletedUser.ID);
            if(user != null)
            {
                if (user.Department == "Finance")
                {
                    BusinessBudget -= user.Salary;
                    var del = new DeletedUser()
                    {
                        ID = user.ID,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        ReasonInput = delReason
                    };
                    await userDbContext.DeletedUsers.AddAsync(del);
                    userDbContext.Users.Remove(user);
                    await userDbContext.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                else if (user.Department == "IT") {
                    ITBudget -= user.Salary;
                    var del = new DeletedUser()
                    {
                        ID = user.ID,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        ReasonInput = delReason
                    };
                    userDbContext.Users.Remove(user);
                    await userDbContext.SaveChangesAsync();
                    return RedirectToAction("Index");

                }
            }
            return NotFound();//mhsgdsggjqgdkwqwk
        }

        public async Task<IActionResult> DeletedUsers() {
            var deletedUsers = await userDbContext.DeletedUsers.ToListAsync();
            return View(deletedUsers); //returns deleted users
        }

    }
}
