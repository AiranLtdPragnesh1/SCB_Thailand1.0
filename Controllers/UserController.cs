using ICS_Thailand.Data;
using Microsoft.AspNetCore.Mvc;

namespace ICS_Thailand.Controllers
{
    public class UserController : Controller
    {
        private readonly ICS_DbContext _context;
        public UserController(ICS_DbContext context)
        {
            _context = context;
        }
        public IActionResult UnlockLogin_User()
        {
            return View();
        }

        public IActionResult UnlockLock_User()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Unlock_AlreadyLoginUser(string UserName)
        {
            var Existuser = _context.UserMaster.Where(um => um.Username == UserName).FirstOrDefault();

            if (Existuser == null)
            {
                return Json(new { success = false, message = "User not found." });
            }
            else
            {
                int userId = Existuser.ID;

                var userToUpdate = _context.UserMaster.FirstOrDefault(u => u.ID == userId);
                if (userToUpdate != null)
                {
                    userToUpdate.IsLoggedIn = 0;
                    _context.SaveChanges();

                    return Json(new { success = true, message = $"User '{UserName}' has been logged out." });
                }
            }

          
            return Json(new { success = false, message = "Error while updating user." });

        }

        [HttpGet]
        public IActionResult Unlock_LockedUser(string UserName)
        {
            var Existuser = _context.UserMaster.Where(um => um.Username == UserName).FirstOrDefault();

            if (Existuser == null)
            {
                return Json(new { success = false, message = "User not found." });
            }
            else
            {
                int userId = Existuser.ID;

                var userToUpdate = _context.UserMaster.FirstOrDefault(u => u.ID == userId);
                if (userToUpdate != null)
                {
                    userToUpdate.IsLoggedIn = 0;
                    userToUpdate.Attemp = 0;
                    userToUpdate.LockedUser = 0;
                    _context.SaveChanges();

                    return Json(new { success = true, message = $"User '{UserName}' has been logged out." });
                }
            }


            return Json(new { success = false, message = "Error while updating user." });

        }

    }
}
