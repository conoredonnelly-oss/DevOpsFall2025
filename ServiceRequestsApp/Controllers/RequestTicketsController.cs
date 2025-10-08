using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ServiceRequestsApp.Data;
using ServiceRequestsApp.Models;
using System.Linq;
using System.Threading.Tasks;


namespace ServiceRequestsApp.Controllers
{
    public class RequestTicketsController : Controller
    {
        private readonly ServiceRequestsContext _context;

        public RequestTicketsController(ServiceRequestsContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var requestTickets = _context.RequestTickets
                .Include(rt => rt.User)
                .Include(rt => rt.RequestTicketType)
                .Include(rt => rt.RequestTicketStatus);
            return View(await requestTickets.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "UserName");
            ViewData["TypeID"] = new SelectList(_context.RequestTicketTypes, "TypeID", "TypeName");
            ViewData["StatusID"] = new SelectList(_context.RequestTicketStatuses, "StatusID", "StatusName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TicketID,UserID,TypeID,StatusID,Description,CreatedDate")] RequestTicket requestTicket)
        {
            requestTicket.CreatedDate = System.DateTime.Now;
            ModelState.Clear();

            if (ModelState.IsValid)
            {
            _context.Add(requestTicket);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "UserName", requestTicket.UserID);
            ViewData["TypeID"] = new SelectList(_context.RequestTicketTypes, "TypeID", "TypeName", requestTicket.TypeID);
            ViewData["StatusID"] = new SelectList(_context.RequestTicketStatuses, "StatusID", "StatusName", requestTicket.StatusID);
            return View(requestTicket);
        }
    }
}
