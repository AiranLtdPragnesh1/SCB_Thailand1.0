using ICS_Thailand.Data;
using ICS_Thailand.Models;
using Microsoft.AspNetCore.Mvc;

namespace ICS_Thailand.Controllers
{
    public class ManageUserController : Controller
    {
        private readonly ICS_DbContext _context;
        public ManageUserController(ICS_DbContext context)
        {
            _context = context;
        }
        public IActionResult ManageUser()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetUserData()
        {
            var UserData = _context.UserMaster.ToList();

            //var UserData = _context.UserMaster
            //.AsEnumerable() // Pull data into memory
            //.Select(um => new
            //{
            //    um.ID,
            //    um.UserName,
            //    um.Password,
            //    um.Role_ID,
            //    Roles = string.Join(", ",
            //        um.Role_ID.Split(',')
            //                  .Select(id => int.TryParse(id, out var i) ? (int?)i : null)
            //                  .Where(id => id.HasValue)
            //                  .Select(id => _context.RoleMaster.FirstOrDefault(rm => rm.Role_Id == id.Value)?.Role)
            //                  .Where(role => !string.IsNullOrEmpty(role))
            //    )
            //})
            //.ToList();

            return Json(new { success = true, message = "Data Fetch successfully", data = UserData });
        }


        [HttpPost]
        public IActionResult AddUpdateUser(UserMaster userMaster, string locations)
        {
            var existingUser = _context.UserMaster
                .FirstOrDefault(um => um.ID == userMaster.ID);

            if (existingUser == null)
            {
                var newUser = new UserMaster
                {
                    Username = userMaster.Username,
                    Password = userMaster.Password,
                    IsAdmin = userMaster.IsAdmin,
                    IsSupervisor = userMaster.IsSupervisor,
                    IsScan = userMaster.IsScan,
                    IsRR = userMaster.IsRR,
                    IsMaker = userMaster.IsMaker,
                    IsChecker = userMaster.IsChecker,
                    IsQc = userMaster.IsQc,
                    IsBank = userMaster.IsBank,
                };

                _context.UserMaster.Add(newUser);
                _context.SaveChanges();

                var userId = newUser.ID;

                if (!string.IsNullOrEmpty(locations))
                {
                    var locationList = locations.Split(',');

                    foreach (var location in locationList)
                    {
                        var userLocation = new UserLocation
                        {
                            UID = userId,
                            UName = newUser.Username,
                            LocationID = int.Parse(location)
                        };
                        _context.UserLocation.Add(userLocation);
                    }

                    _context.SaveChanges();
                }
                return Json(new { success = true, message = "User added successfully" });
            }
            else
            {
                // Update existing user if necessary
                existingUser.Username = userMaster.Username;
                existingUser.Password = userMaster.Password;
                existingUser.IsAdmin = userMaster.IsAdmin;
                existingUser.IsSupervisor = userMaster.IsSupervisor;
                existingUser.IsScan = userMaster.IsScan;
                existingUser.IsRR = userMaster.IsRR;
                existingUser.IsMaker = userMaster.IsMaker;
                existingUser.IsChecker = userMaster.IsChecker;
                existingUser.IsQc = userMaster.IsQc;
                existingUser.IsBank = userMaster.IsBank;

                _context.SaveChanges();

                if (!string.IsNullOrEmpty(locations))
                {
                    var locationList = locations.Split(',');

                    // Remove existing locations
                    var existingLocations = _context.UserLocation
                        .Where(ul => ul.UID == existingUser.ID)
                        .ToList();

                    _context.UserLocation.RemoveRange(existingLocations);

                    // Add new locations
                    foreach (var location in locationList)
                    {
                        var userLocation = new UserLocation
                        {
                            UID = existingUser.ID,
                            UName = existingUser.Username,
                            LocationID = int.Parse(location)
                        };
                        _context.UserLocation.Add(userLocation);
                    }

                    _context.SaveChanges();
                }

                return Json(new { success = true, message = "User updated successfully" });
            }
        }


        [HttpDelete]
        public IActionResult DeleteUser(int userId)
        {
            var User = _context.UserMaster.Where(um => um.ID == userId).FirstOrDefault();
            if (User != null)
            {
                _context.UserMaster.Remove(User);
                _context.SaveChanges();
            }

            return Json(new { success = true, message = "User Deleted successfully" });
        }
    }
}
