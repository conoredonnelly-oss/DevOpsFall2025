using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceRequestsApp.Data;
using ServiceRequestsApp.Models;
using System.Linq;
using System.Threading.Tasks;


namespace ServiceRequestsApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly ServiceRequestsContext _context;

        public UsersController(ServiceRequestsContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserID,UserName,UserEmail")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }
    }

}
