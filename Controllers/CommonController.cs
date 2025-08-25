using ICS_Thailand.Data;
using Microsoft.AspNetCore.Mvc;

namespace ICS_Thailand.Controllers
{
    public class CommonController : Controller
    {
        private readonly ICS_DbContext _context;
        public CommonController(ICS_DbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetLocationName()
        {
            var LocationDtl = _context.LocationMaster.ToList();
            return Json(new { success = true, message = "Data fetched successfully.", data = LocationDtl });

        }

        [HttpPost]
        public IActionResult UserBatchUnLock(long BatchNo)
        {
            var BatchUpdate = _context.Batch.FirstOrDefault(c => c.BatchNo == BatchNo);

            if (BatchUpdate != null)
            {
                BatchUpdate.User_Lock = 0;
                _context.SaveChanges();
            }
            return Json(new { success = true, message = "User not found." });
        }


    }
}
