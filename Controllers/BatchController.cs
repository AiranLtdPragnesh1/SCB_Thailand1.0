using ICS_Thailand.Data;
using ICS_Thailand.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ICS_Thailand.Controllers
{
    public class BatchController : Controller
    {
        private readonly ICS_DbContext _context;
        public BatchController(ICS_DbContext context)
        {
            _context = context;
        }
        public IActionResult CreateBatch()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Batch()
        {
            string todayPrefix = DateTime.Today.ToString("yyyyMMdd");
            var today = DateTime.Today;
            var locationID = HttpContext.Session.GetInt32("LocationId");
            var locationname = _context.LocationMaster.Where(lm => lm.LocationID == locationID).FirstOrDefault();
            var userId = Convert.ToInt32(HttpContext.Session.GetInt32("UserID"));

            var IsScan = _context.UserMaster.Where(um => um.ID == userId).FirstOrDefault();

            if (IsScan.IsScan == 0)
            {

                return Json(new
                {
                    success = false,
                    message = "Only Scanning User Can Create Batch"
                });
            }

            var lastBatch = _context.Batch
                .Where(b => b.BatchNo.ToString().StartsWith(locationID + todayPrefix)) // Find batches starting with today's date
                .OrderByDescending(b => b.BatchNo) // Order by BatchNo to get the last one
                .FirstOrDefault();

            long newBatchSuffix = 1; // Default suffix if no batches exist for today
            if (lastBatch != null)
            {
                string lastBatchNoStr = lastBatch.BatchNo.ToString();
                string suffixStr = lastBatchNoStr.Substring(todayPrefix.Length + locationID.ToString().Length); // Get the suffix part
                int lastBatchSuffix = int.Parse(suffixStr); // Convert to int
                newBatchSuffix = lastBatchSuffix + 1; // Increment the numeric part

                var EndBNo = _context.LocationMaster
                              .FirstOrDefault(bs => bs.LocationID == locationID);

                var endBatchSuffix = (long)EndBNo.EndBatchNo;
                if (newBatchSuffix > endBatchSuffix)
                {
                    return RedirectToAction("DisplayBatch", "Batch");
                }
            }
            else
            {
                var StartBNo = _context.LocationMaster
                             .FirstOrDefault(bs => bs.LocationID == locationID);

                newBatchSuffix = (long)StartBNo.StartBatchNo;
            }

            string newBatchNo = locationID + todayPrefix + newBatchSuffix.ToString("D5");

            var batch = new Batch
            {
                BatchDate = DateTime.Today, // Set today's date by default
                BatchNo = long.Parse(newBatchNo), // Convert the new batch number to long
                LocationID = locationID.HasValue ? locationID.Value : 0, // Assign locationID to the batch
                LocationName = locationname.LocationName,
                BatchAmount = 0,
                TotalSlips = 0,
                TotalChqs = 0,
                BatchStatus = 0,
                XMLFileName = "",
                ImgFileName = "",
                ClearingType = "01",
                CreatedOn = DateTime.Now,
                //CreatedBy = 0,
                CreatedBy = userId,
                User_Lock = userId
            };

            if (ModelState.IsValid)
            {
                _context.Batch.Add(batch); // Add the batch entity
                _context.SaveChanges(); // Save changes to the database

                // Set a success message and redirect to the Display Batch view
                // TempData["SuccessMessage"] = $"Batch {newBatchNo} created successfully!";
                //return RedirectToAction("DisplayBatch", "Batch", new { selectedBatchNo = newBatchNo,BatchId = batch.BatchID });
                TempData["IsInScanView"] = false;
                TempData["IsInOptionView"] = false;
                TempData["IsInReportView"] = false;
                TempData["IsInAdminView"] = false;
                TempData["IsInProfileView"] = false;
                //return RedirectToAction("Scan", "Home", new { selectedBatchNo = newBatchNo, BatchId = batch.BatchID });
                return Json(new { selectedBatchNo = newBatchNo, BatchId = batch.BatchID });

            }

            // If validation fails, return the same view to show errors
            return View(Batch);
        }


        [HttpGet]
        public IActionResult GetBatchData()
        {
            var Batchdata = _context.Batch.ToList();
            return Json(new { success = true, message = "Data fetched successfully.", data = Batchdata });
        }








        //[HttpGet]
        //public IActionResult GetBatchData(int locID, string calledFrom, string locationName, string status)
        //{
        //    var btstatus = HttpContext.Session.GetString("Statuss") ?? string.Empty;
        //    //HttpContext.Session.SetString("Status", status);
        //    //var btstatus = HttpContext.Session.GetString("Status");

        //    if (!string.IsNullOrEmpty(status) && status != "all")
        //    {
        //        HttpContext.Session.SetString("Statuss", status ?? string.Empty);
        //        btstatus = HttpContext.Session.GetString("Statuss") ?? string.Empty;
        //    }
        //    else if (status == "all")
        //    {
        //        status = "";
        //        HttpContext.Session.SetString("Statuss", status ?? string.Empty);
        //        btstatus = HttpContext.Session.GetString("Statuss") ?? string.Empty;
        //    }
        //    //else
        //    //{
        //    //    HttpContext.Session.SetString("Statuss", status ?? string.Empty);
        //    //    btstatus = HttpContext.Session.GetString("Statuss") ?? string.Empty;
        //    //}




        //    var today = DateTime.Today;
        //    var locationID = 0;
        //    if (locID != 0)
        //    {
        //        locationID = locID;
        //    }
        //    else
        //    {
        //        locationID = Convert.ToInt32(HttpContext.Session.GetInt32("LocationId"));
        //    }

        //    var userId = Convert.ToInt32(HttpContext.Session.GetInt32("UserID"));
        //    var locationIDs = new List<int>();
        //    var userrights = _context.UserMaster.Where(ur => ur.UID == userId).FirstOrDefault();

        //    List<object> todaysBatches = new List<object>();
        //    // Get all LocationIDs allocated to the user
        //    locationIDs = _context.UserLocation.Where(ul => ul.UID == userId).Select(ul => ul.LocationID).ToList();

        //    if (userrights.IsScan == 1)
        //    {


        //        if (locationName == null || locationName == "" || locationName == "0")
        //        {
        //            var batchesWithSlips = from b in _context.Batch
        //                                   join lm in _context.LocationMaster on b.LocationID equals lm.LocationID
        //                                   join se in _context.Slip_Entry on b.BatchID equals se.BatchID into seGroup
        //                                   join um_maker in _context.UserMaster on b.M_By equals um_maker.UID into um_makerGroup
        //                                   from maker in um_makerGroup.DefaultIfEmpty()
        //                                   join um_checker in _context.UserMaster on b.C_By equals um_checker.UID into um_checkerGroup
        //                                   from checker in um_checkerGroup.DefaultIfEmpty()
        //                                   join um_qc in _context.UserMaster on b.Q_By equals um_qc.UID into um_qcGroup
        //                                   from qc in um_qcGroup.DefaultIfEmpty()
        //                                   where (b.BatchDate == today && b.LocationID == locationID) && b.IsDeleted == 0 && b.BatchStatus == 0 &&
        //                                         (b.M_By == 0 || b.C_By == 0 || b.Q_By == 0 || b.M_By != 0 || b.C_By != 0 || b.Q_By != 0)
        //                                   select new
        //                                   {
        //                                       b.BatchID,
        //                                       b.BatchNo,
        //                                       b.BatchDate,
        //                                       b.BatchAmount,
        //                                       b.TotalSlips,
        //                                       b.BatchStatus,
        //                                       b.OCR_Status,
        //                                       b.XMLFileName,
        //                                       b.ImgFileName,
        //                                       b.ClearingType,
        //                                       b.CreatedOn,
        //                                       b.CreatedBy,
        //                                       b.UpdatedOn,
        //                                       b.UpdatedBy,
        //                                       b.User_Lock,
        //                                       b.Batch_Type,
        //                                       b.Hold_Batch_Slip,
        //                                       lm.LocationName,
        //                                       lm.HubLocationName,
        //                                       maker = maker.UName,
        //                                       checker = checker.UName,
        //                                       qc = qc.UName,
        //                                       Slips = seGroup
        //                                   };

        //            todaysBatches = batchesWithSlips
        //                .Select(batch => new
        //                {
        //                    batch.BatchID,
        //                    batch.BatchNo,
        //                    batch.BatchDate,
        //                    batch.BatchAmount,
        //                    batch.TotalSlips,
        //                    batch.BatchStatus,
        //                    batch.OCR_Status,
        //                    batch.XMLFileName,
        //                    batch.ImgFileName,
        //                    batch.ClearingType,
        //                    batch.CreatedOn,
        //                    batch.CreatedBy,
        //                    batch.UpdatedOn,
        //                    batch.UpdatedBy,
        //                    batch.LocationName,
        //                    batch.HubLocationName,
        //                    batch.User_Lock,
        //                    batch.Batch_Type,
        //                    batch.Hold_Batch_Slip,
        //                    batch.maker,
        //                    batch.checker,
        //                    batch.qc,
        //                    SlipID_Count = batch.Slips.Count(),
        //                    TotalChqs = batch.Slips.Sum(s => s.TotalChqs)
        //                })
        //                .Cast<object>()
        //                .ToList();
        //        }
        //        else
        //        {
        //            var batchesWithSlips = from b in _context.Batch
        //                                   join lm in _context.LocationMaster on b.LocationID equals lm.LocationID
        //                                   join se in _context.Slip_Entry on b.BatchID equals se.BatchID into seGroup
        //                                   join um_maker in _context.UserMaster on b.M_By equals um_maker.UID into um_makerGroup
        //                                   from maker in um_makerGroup.DefaultIfEmpty()
        //                                   join um_checker in _context.UserMaster on b.C_By equals um_checker.UID into um_checkerGroup
        //                                   from checker in um_checkerGroup.DefaultIfEmpty()
        //                                   join um_qc in _context.UserMaster on b.Q_By equals um_qc.UID into um_qcGroup
        //                                   from qc in um_qcGroup.DefaultIfEmpty()
        //                                   where (b.BatchDate == today && b.LocationName == locationName) && b.IsDeleted == 0 && b.BatchStatus == 0 &&
        //                                         (b.M_By == 0 || b.C_By == 0 || b.Q_By == 0 || b.M_By != 0 || b.C_By != 0 || b.Q_By != 0)
        //                                   select new
        //                                   {
        //                                       b.BatchID,
        //                                       b.BatchNo,
        //                                       b.BatchDate,
        //                                       b.BatchAmount,
        //                                       b.TotalSlips,
        //                                       b.BatchStatus,
        //                                       b.OCR_Status,
        //                                       b.XMLFileName,
        //                                       b.ImgFileName,
        //                                       b.ClearingType,
        //                                       b.CreatedOn,
        //                                       b.CreatedBy,
        //                                       b.UpdatedOn,
        //                                       b.UpdatedBy,
        //                                       b.User_Lock,
        //                                       b.Batch_Type,
        //                                       b.Hold_Batch_Slip,
        //                                       lm.LocationName,
        //                                       lm.HubLocationName,
        //                                       maker = maker.UName,
        //                                       checker = checker.UName,
        //                                       qc = qc.UName,
        //                                       Slips = seGroup
        //                                   };

        //            todaysBatches = batchesWithSlips
        //                .Select(batch => new
        //                {
        //                    batch.BatchID,
        //                    batch.BatchNo,
        //                    batch.BatchDate,
        //                    batch.BatchAmount,
        //                    batch.TotalSlips,
        //                    batch.BatchStatus,
        //                    batch.OCR_Status,
        //                    batch.XMLFileName,
        //                    batch.ImgFileName,
        //                    batch.ClearingType,
        //                    batch.CreatedOn,
        //                    batch.CreatedBy,
        //                    batch.UpdatedOn,
        //                    batch.UpdatedBy,
        //                    batch.LocationName,
        //                    batch.HubLocationName,
        //                    batch.User_Lock,
        //                    batch.Batch_Type,
        //                    batch.Hold_Batch_Slip,
        //                    batch.maker,
        //                    batch.checker,
        //                    batch.qc,
        //                    SlipID_Count = batch.Slips.Count(),
        //                    TotalChqs = batch.Slips.Sum(s => s.TotalChqs)
        //                })
        //                .Cast<object>()
        //                .ToList();

        //        }



        //    }
        //    else
        //    {
        //        if (!string.IsNullOrEmpty(btstatus))
        //        {
        //            var batchesWithSlips = from b in _context.Batch
        //                                   join lm in _context.LocationMaster on b.LocationID equals lm.LocationID
        //                                   join se in _context.Slip_Entry on b.BatchID equals se.BatchID into seGroup
        //                                   join um_maker in _context.UserMaster on b.M_By equals um_maker.UID into um_makerGroup
        //                                   from maker in um_makerGroup.DefaultIfEmpty()
        //                                   join um_checker in _context.UserMaster on b.C_By equals um_checker.UID into um_checkerGroup
        //                                   from checker in um_checkerGroup.DefaultIfEmpty()
        //                                   join um_qc in _context.UserMaster on b.Q_By equals um_qc.UID into um_qcGroup
        //                                   from qc in um_qcGroup.DefaultIfEmpty()
        //                                   where b.BatchDate == today && /*locationIDs.Contains(b.LocationID) &&*/ b.IsDeleted == 0 && b.BatchStatus == Convert.ToUInt32(btstatus) && b.BatchStatus != 0 &&
        //                                         (b.M_By == 0 || b.C_By == 0 || b.Q_By == 0 || b.M_By != 0 || b.C_By != 0 || b.Q_By != 0)
        //                                   select new
        //                                   {
        //                                       b.BatchID,
        //                                       b.BatchNo,
        //                                       b.BatchDate,
        //                                       b.BatchAmount,
        //                                       b.TotalSlips,
        //                                       b.BatchStatus,
        //                                       b.OCR_Status,
        //                                       b.XMLFileName,
        //                                       b.ImgFileName,
        //                                       b.ClearingType,
        //                                       b.CreatedOn,
        //                                       b.CreatedBy,
        //                                       b.UpdatedOn,
        //                                       b.UpdatedBy,
        //                                       b.User_Lock,
        //                                       b.Batch_Type,
        //                                       b.Hold_Batch_Slip,
        //                                       lm.LocationName,
        //                                       lm.HubLocationName,
        //                                       maker = maker.UName,
        //                                       checker = checker.UName,
        //                                       qc = qc.UName,
        //                                       Slips = seGroup
        //                                   };

        //            todaysBatches = batchesWithSlips
        //                .Select(batch => new
        //                {
        //                    batch.BatchID,
        //                    batch.BatchNo,
        //                    batch.BatchDate,
        //                    batch.BatchAmount,
        //                    batch.TotalSlips,
        //                    batch.BatchStatus,
        //                    batch.OCR_Status,
        //                    batch.XMLFileName,
        //                    batch.ImgFileName,
        //                    batch.ClearingType,
        //                    batch.CreatedOn,
        //                    batch.CreatedBy,
        //                    batch.UpdatedOn,
        //                    batch.UpdatedBy,
        //                    batch.LocationName,
        //                    batch.HubLocationName,
        //                    batch.User_Lock,
        //                    batch.Batch_Type,
        //                    batch.Hold_Batch_Slip,
        //                    batch.maker,
        //                    batch.checker,
        //                    batch.qc,
        //                    SlipID_Count = batch.Slips.Count(),
        //                    TotalChqs = batch.Slips.Sum(s => s.TotalChqs)
        //                })
        //                .Cast<object>()
        //                .ToList();
        //        }
        //        else if (calledFrom.IsNullOrEmpty())
        //        {
        //            var batchesWithSlips = from b in _context.Batch
        //                                   join lm in _context.LocationMaster on b.LocationID equals lm.LocationID
        //                                   join se in _context.Slip_Entry on b.BatchID equals se.BatchID into seGroup
        //                                   join um_maker in _context.UserMaster on b.M_By equals um_maker.UID into um_makerGroup
        //                                   from maker in um_makerGroup.DefaultIfEmpty()
        //                                   join um_checker in _context.UserMaster on b.C_By equals um_checker.UID into um_checkerGroup
        //                                   from checker in um_checkerGroup.DefaultIfEmpty()
        //                                   join um_qc in _context.UserMaster on b.Q_By equals um_qc.UID into um_qcGroup
        //                                   from qc in um_qcGroup.DefaultIfEmpty()
        //                                   where b.BatchDate == today && /*locationIDs.Contains(b.LocationID) &&*/ b.IsDeleted == 0 && b.BatchStatus != 0 &&
        //                                         (b.M_By == 0 || b.C_By == 0 || b.Q_By == 0 || b.M_By != 0 || b.C_By != 0 || b.Q_By != 0)
        //                                   select new
        //                                   {
        //                                       b.BatchID,
        //                                       b.BatchNo,
        //                                       b.BatchDate,
        //                                       b.BatchAmount,
        //                                       b.TotalSlips,
        //                                       b.BatchStatus,
        //                                       b.OCR_Status,
        //                                       b.XMLFileName,
        //                                       b.ImgFileName,
        //                                       b.ClearingType,
        //                                       b.CreatedOn,
        //                                       b.CreatedBy,
        //                                       b.UpdatedOn,
        //                                       b.UpdatedBy,
        //                                       b.User_Lock,
        //                                       b.Batch_Type,
        //                                       b.Hold_Batch_Slip,
        //                                       lm.LocationName,
        //                                       lm.HubLocationName,
        //                                       maker = maker.UName,
        //                                       checker = checker.UName,
        //                                       qc = qc.UName,
        //                                       Slips = seGroup
        //                                   };

        //            todaysBatches = batchesWithSlips
        //                .Select(batch => new
        //                {
        //                    batch.BatchID,
        //                    batch.BatchNo,
        //                    batch.BatchDate,
        //                    batch.BatchAmount,
        //                    batch.TotalSlips,
        //                    batch.BatchStatus,
        //                    batch.OCR_Status,
        //                    batch.XMLFileName,
        //                    batch.ImgFileName,
        //                    batch.ClearingType,
        //                    batch.CreatedOn,
        //                    batch.CreatedBy,
        //                    batch.UpdatedOn,
        //                    batch.UpdatedBy,
        //                    batch.LocationName,
        //                    batch.HubLocationName,
        //                    batch.User_Lock,
        //                    batch.Batch_Type,
        //                    batch.Hold_Batch_Slip,
        //                    batch.maker,
        //                    batch.checker,
        //                    batch.qc,
        //                    SlipID_Count = batch.Slips.Count(),
        //                    TotalChqs = batch.Slips.Sum(s => s.TotalChqs)
        //                })
        //                .Cast<object>()
        //                .ToList();
        //        }
        //        else
        //        {
        //            if (locationName == null || locationName == "")
        //            {


        //                var batchesWithSlips = from b in _context.Batch
        //                                       join lm in _context.LocationMaster on b.LocationID equals lm.LocationID
        //                                       join se in _context.Slip_Entry on b.BatchID equals se.BatchID into seGroup
        //                                       join um_maker in _context.UserMaster on b.M_By equals um_maker.UID into um_makerGroup
        //                                       from maker in um_makerGroup.DefaultIfEmpty()
        //                                       join um_checker in _context.UserMaster on b.C_By equals um_checker.UID into um_checkerGroup
        //                                       from checker in um_checkerGroup.DefaultIfEmpty()
        //                                       join um_qc in _context.UserMaster on b.Q_By equals um_qc.UID into um_qcGroup
        //                                       from qc in um_qcGroup.DefaultIfEmpty()
        //                                       where (b.BatchDate == today && b.LocationID == locationID) && b.IsDeleted == 0 && b.BatchStatus != 0 &&
        //                                             (b.M_By == 0 || b.C_By == 0 || b.Q_By == 0 || b.M_By != 0 || b.C_By != 0 || b.Q_By != 0)
        //                                       select new
        //                                       {
        //                                           b.BatchID,
        //                                           b.BatchNo,
        //                                           b.BatchDate,
        //                                           b.BatchAmount,
        //                                           b.TotalSlips,
        //                                           b.BatchStatus,
        //                                           b.OCR_Status,
        //                                           b.XMLFileName,
        //                                           b.ImgFileName,
        //                                           b.ClearingType,
        //                                           b.CreatedOn,
        //                                           b.CreatedBy,
        //                                           b.UpdatedOn,
        //                                           b.UpdatedBy,
        //                                           b.User_Lock,
        //                                           b.Batch_Type,
        //                                           b.Hold_Batch_Slip,
        //                                           lm.LocationName,
        //                                           lm.HubLocationName,
        //                                           maker = maker.UName,
        //                                           checker = checker.UName,
        //                                           qc = qc.UName,
        //                                           Slips = seGroup
        //                                       };

        //                todaysBatches = batchesWithSlips
        //                    .Select(batch => new
        //                    {
        //                        batch.BatchID,
        //                        batch.BatchNo,
        //                        batch.BatchDate,
        //                        batch.BatchAmount,
        //                        batch.TotalSlips,
        //                        batch.BatchStatus,
        //                        batch.OCR_Status,
        //                        batch.XMLFileName,
        //                        batch.ImgFileName,
        //                        batch.ClearingType,
        //                        batch.CreatedOn,
        //                        batch.CreatedBy,
        //                        batch.UpdatedOn,
        //                        batch.UpdatedBy,
        //                        batch.LocationName,
        //                        batch.HubLocationName,
        //                        batch.User_Lock,
        //                        batch.Batch_Type,
        //                        batch.Hold_Batch_Slip,
        //                        batch.maker,
        //                        batch.checker,
        //                        batch.qc,
        //                        SlipID_Count = batch.Slips.Count(),
        //                        TotalChqs = batch.Slips.Sum(s => s.TotalChqs)
        //                    })
        //                    .Cast<object>()
        //                    .ToList();
        //            }
        //            else
        //            {
        //                var batchesWithSlips = from b in _context.Batch
        //                                       join lm in _context.LocationMaster on b.LocationID equals lm.LocationID
        //                                       join se in _context.Slip_Entry on b.BatchID equals se.BatchID into seGroup
        //                                       join um_maker in _context.UserMaster on b.M_By equals um_maker.UID into um_makerGroup
        //                                       from maker in um_makerGroup.DefaultIfEmpty()
        //                                       join um_checker in _context.UserMaster on b.C_By equals um_checker.UID into um_checkerGroup
        //                                       from checker in um_checkerGroup.DefaultIfEmpty()
        //                                       join um_qc in _context.UserMaster on b.Q_By equals um_qc.UID into um_qcGroup
        //                                       from qc in um_qcGroup.DefaultIfEmpty()
        //                                       where (b.BatchDate == today && b.LocationName == locationName) && b.IsDeleted == 0 && b.BatchStatus != 0 &&
        //                                             (b.M_By == 0 || b.C_By == 0 || b.Q_By == 0 || b.M_By != 0 || b.C_By != 0 || b.Q_By != 0)
        //                                       select new
        //                                       {
        //                                           b.BatchID,
        //                                           b.BatchNo,
        //                                           b.BatchDate,
        //                                           b.BatchAmount,
        //                                           b.TotalSlips,
        //                                           b.BatchStatus,
        //                                           b.OCR_Status,
        //                                           b.XMLFileName,
        //                                           b.ImgFileName,
        //                                           b.ClearingType,
        //                                           b.CreatedOn,
        //                                           b.CreatedBy,
        //                                           b.UpdatedOn,
        //                                           b.UpdatedBy,
        //                                           b.User_Lock,
        //                                           b.Batch_Type,
        //                                           b.Hold_Batch_Slip,
        //                                           lm.LocationName,
        //                                           lm.HubLocationName,
        //                                           maker = maker.UName,
        //                                           checker = checker.UName,
        //                                           qc = qc.UName,
        //                                           Slips = seGroup
        //                                       };

        //                todaysBatches = batchesWithSlips
        //                    .Select(batch => new
        //                    {
        //                        batch.BatchID,
        //                        batch.BatchNo,
        //                        batch.BatchDate,
        //                        batch.BatchAmount,
        //                        batch.TotalSlips,
        //                        batch.BatchStatus,
        //                        batch.OCR_Status,
        //                        batch.XMLFileName,
        //                        batch.ImgFileName,
        //                        batch.ClearingType,
        //                        batch.CreatedOn,
        //                        batch.CreatedBy,
        //                        batch.UpdatedOn,
        //                        batch.UpdatedBy,
        //                        batch.LocationName,
        //                        batch.HubLocationName,
        //                        batch.User_Lock,
        //                        batch.Batch_Type,
        //                        batch.Hold_Batch_Slip,
        //                        batch.maker,
        //                        batch.checker,
        //                        batch.qc,
        //                        SlipID_Count = batch.Slips.Count(),
        //                        TotalChqs = batch.Slips.Sum(s => s.TotalChqs)
        //                    })
        //                    .Cast<object>()
        //                    .ToList();
        //            }

        //        }
        //    }
        //    return Json(todaysBatches);
        //}

    }
}
