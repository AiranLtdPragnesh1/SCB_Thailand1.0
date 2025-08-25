using ICS_Thailand.Data;
using ICS_Thailand.Interface;
using ICS_Thailand.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace ICS_Thailand.Controllers
{
    public class LoginController : Controller
    {
        private readonly ICS_DbContext _context;
        private readonly IUserSessionService _userSessionService;

        public LoginController(ICS_DbContext context, IUserSessionService userSessionService)
        {
            _context = context;
            _userSessionService = userSessionService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetUserdata(string username)
        {
            var Userdata = _context.UserMaster.Where(u => u.Username == username).ToList();
            return Json(new { Userdata });
        }


        [HttpGet]
        public JsonResult ConfirmPassword(int Userid, string Password)
        {
            var GetPassword = _context.UserMaster.Where(u => u.ID == Userid).FirstOrDefault();
            if (GetPassword.Attemp < 5)
            {
                if (GetPassword.Password != Password)
                {
                    GetPassword.Attemp += 1;
                    _context.SaveChanges();
                }
            }
            else
            {
                GetPassword.LockedUser = 1;
                _context.SaveChanges();
            }

            return Json(new { GetPassword });
        }



        [HttpPost]
        public IActionResult Login(string username, string password)
        {

             UserLocation userlocation = null;
            var user = _context.UserMaster
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            //// Store the user's LocationId and UserRole in the session
            //HttpContext.Session.SetInt32("UserID", user.ID);
            //HttpContext.Session.SetString("UserName", user.Username);

            //return RedirectToAction("Index", "Home", new { locationId = userlocation.LocationID });
           // return RedirectToAction("Index", "Home");

            if (user.IsScan == 1)
            {
                userlocation = _context.UserLocation.FirstOrDefault(ul => ul.UID == user.ID);

                if (user.IsLoggedIn == 0)
                {
                    HttpContext.Session.SetInt32("UserID", user.ID);
                    HttpContext.Session.SetString("UserName", user.Username);
                    HttpContext.Session.SetInt32("LocationId", userlocation.LocationID);

                    var location = _context.LocationMaster
                      .FirstOrDefault(l => l.LocationID == userlocation.LocationID);
                    if (location != null)
                    {
                        // Store the LocationName in the session
                        HttpContext.Session.SetString("LocationName", location.LocationName);
                        HttpContext.Session.SetString("LocationName", location.HubLocationName);
                        HttpContext.Session.SetString("LocationCode", location.LocCode);
                    }

                    user.IsLoggedIn = 1;
                    user.Attemp = 0;
                    _context.SaveChanges();

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["AlreadyLoggedIn"] = true;
                    //return RedirectToAction("Index", "Login");
                    var AlreadyLoggedIn = true;
                    return Json(new { AlreadyLoggedIn });
                }


            }
            else if (user != null)
            {
                if (user.IsLoggedIn == 0)
                {

                    HttpContext.Session.SetInt32("UserID", user.ID);
                    HttpContext.Session.SetString("UserName", user.Username);

                    user.IsLoggedIn = 1;
                    user.Attemp = 0;
                    _context.SaveChanges();

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["AlreadyLoggedIn"] = true;
                    var AlreadyLoggedIn = true;
                    //return RedirectToAction("Index", "Login");
                    return Json(new { AlreadyLoggedIn });
                }

            }

            //// Display an error message if the credentials are invalid
            ViewBag.ErrorMessage = "Invalid credentials";
            return View("Index");


        }


        public IActionResult Logout()
        {
            var UserId = HttpContext.Session.GetInt32("UserID");

            if (UserId != null)
            {

                var logoutuser = _context.UserMaster.Where(um => um.ID == UserId).FirstOrDefault();
                logoutuser.IsLoggedIn = 0;
                _context.SaveChanges();
            }

            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Home");

        }
    }
}
