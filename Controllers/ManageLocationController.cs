using ICS_Thailand.Data;
using ICS_Thailand.Models;
using Microsoft.AspNetCore.Mvc;

namespace ICS_Thailand.Controllers
{
    public class ManageLocationController : Controller
    {
        private readonly ICS_DbContext _context;

        public ManageLocationController(ICS_DbContext context)
        {
            _context = context;
        }
        public IActionResult ManageLocation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult VerifyHubLocationName(string hublocationname)
        {
            var hubName = _context.LocationMaster.Where(lm => lm.HubLocationName == hublocationname).FirstOrDefault();
            return Json(new { success = true, Data = hubName });
        }


        [HttpGet]
        public IActionResult GetAllLocation()
        {
            var GetAllLocation = _context.LocationMaster.ToList();
            return Json(new { success = true, Data = GetAllLocation });
        }


        [HttpPost]
        public IActionResult AddUpdateLocation(LocationMaster locationmaster)
        {
            var existingLocation = _context.LocationMaster
                .FirstOrDefault(lm => lm.LocationID == locationmaster.LocationID);

            if (existingLocation == null)
            {
                var newLocation = new LocationMaster
                {
                    LocationName = locationmaster.LocationName,
                    HubLocationName = locationmaster.HubLocationName,
                    LocCode = locationmaster.LocCode,
                    CHMCode = locationmaster.CHMCode,
                    VendorName = locationmaster.VendorName,
                    HubLocationId = locationmaster.HubLocationId,
                    TruncatingRoutNo = locationmaster.TruncatingRoutNo,
                    IFSCCode = locationmaster.IFSCCode,
                    ClearingTypeGefu = locationmaster.ClearingTypeGefu,
                    ClearingTypeXML = locationmaster.ClearingTypeXML,
                    TransactionBranch = locationmaster.TransactionBranch,
                    TransMne = locationmaster.TransMne,
                    firstThree0Digit = locationmaster.firstThree0Digit,
                    lastThree0Digit = locationmaster.lastThree0Digit,
                    Trf_Micr = locationmaster.Trf_Micr
                };

                _context.LocationMaster.Add(newLocation);
            }
            else
            {
                existingLocation.LocationName = locationmaster.LocationName;
                existingLocation.HubLocationName = locationmaster.HubLocationName;
                existingLocation.LocCode = locationmaster.LocCode;
                existingLocation.CHMCode = locationmaster.CHMCode;
                existingLocation.VendorName = locationmaster.VendorName;
                existingLocation.HubLocationId = locationmaster.HubLocationId;
                existingLocation.TruncatingRoutNo = locationmaster.TruncatingRoutNo;
                existingLocation.IFSCCode = locationmaster.IFSCCode;
                existingLocation.ClearingTypeGefu = locationmaster.ClearingTypeGefu;
                existingLocation.ClearingTypeXML = locationmaster.ClearingTypeXML;
                existingLocation.TransactionBranch = locationmaster.TransactionBranch;
                existingLocation.TransMne = locationmaster.TransMne;
                existingLocation.firstThree0Digit = locationmaster.firstThree0Digit;
                existingLocation.lastThree0Digit = locationmaster.lastThree0Digit;
                existingLocation.Trf_Micr = locationmaster.Trf_Micr;

                _context.LocationMaster.Update(existingLocation);
            }

            _context.SaveChanges();

            return Json(new { success = true, LocData = locationmaster });
        }
    }
}
