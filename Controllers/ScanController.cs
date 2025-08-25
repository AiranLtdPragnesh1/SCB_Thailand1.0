using ICS_Thailand.Data;
using Microsoft.AspNetCore.Mvc;

namespace ICS_Thailand.Controllers
{
    public class ScanController : Controller
    {
        private readonly ICS_DbContext _context;
        public ScanController(ICS_DbContext context)
        {
            _context = context;
        }

        public IActionResult Scan()
        {
            return View();
        }
    }
}
