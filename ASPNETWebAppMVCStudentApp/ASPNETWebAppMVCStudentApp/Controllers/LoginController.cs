using System.Linq;
using System.Web.Mvc;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    public class LoginController : Controller
    {
        private SchoolDBEntities db = new SchoolDBEntities();

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(string username, string password)
        {
            var user = db.tblUsers.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                Session["UserID"] = user.UserID;
                return RedirectToAction("Index", "Students");
            }
            ViewBag.Error = "Invalid credentials";
            return View();
        }
    }
}