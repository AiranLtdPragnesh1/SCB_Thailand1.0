using ICS_Thailand.Data;
using ICS_Thailand.Models;
using Microsoft.AspNetCore.Mvc;

namespace ICS_Thailand.Controllers
{
    public class ClientMasterController : Controller
    {
        private readonly ICS_DbContext _context;
        public ClientMasterController(ICS_DbContext context)
        {
            _context = context;
        }
        public IActionResult ClientMaster()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetClientsData()
        {
            var ClientData = _context.Client_Master.ToList();
            return Json(new { success = true, message = "Data Fetch successfully", data = ClientData });
        }


        [HttpPost]
        public IActionResult AddUpdateClient(Client_Master client_Master)
        {
            var existingClient = _context.Client_Master
                .FirstOrDefault(um => um.ClientID == client_Master.ClientID);

            if (existingClient == null)
            {
                var newClient = new Client_Master
                {
                    CustomerID = client_Master.CustomerID,
                    CreditAccount = client_Master.CreditAccount,
                    CustomerName = client_Master.CustomerName,
                    Product = client_Master.Product,
                    ProductUCC = client_Master.ProductUCC,
                    CurrencyCode = client_Master.CurrencyCode,
                    Drawer = client_Master.Drawer,
                    CustomerRefFlag = client_Master.CustomerRefFlag,
                    Remark_Flag = client_Master.Remark_Flag,
                };

                _context.Client_Master.Add(newClient);
                _context.SaveChanges();


                return Json(new { success = true, message = "Client added successfully" });
            }
            else
            {
                // Update existing user if necessary
                existingClient.CustomerID = client_Master.CustomerID;
                existingClient.CreditAccount = client_Master.CreditAccount;
                existingClient.CustomerName = client_Master.CustomerName;
                existingClient.Product = client_Master.Product;
                existingClient.ProductUCC = client_Master.ProductUCC;
                existingClient.CurrencyCode = client_Master.CurrencyCode;
                existingClient.Drawer = client_Master.Drawer;
                existingClient.CustomerRefFlag = client_Master.CustomerRefFlag;
                existingClient.Remark_Flag = client_Master.Remark_Flag;

                _context.SaveChanges();

                return Json(new { success = true, message = "Client updated successfully" });
            }
        }


        [HttpDelete]
        public IActionResult DeleteClient(int clientId)
        {
            var Client = _context.Client_Master.Where(um => um.ClientID == clientId).FirstOrDefault();
            if (Client != null)
            {
                _context.Client_Master.Remove(Client);
                _context.SaveChanges();
            }

            return Json(new { success = true, message = "Client Deleted successfully" });
        }

    }
}
