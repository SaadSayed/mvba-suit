using System.Web.Mvc;

namespace SuitSystem.Web.Controllers
{
    public class UIController : Controller
    {
        // [DoesNotWriteToSqlServer(Order = 10)]
        public ActionResult Index()
        {
            // ReSharper disable once Mvc.ViewNotResolved
            return View();
        }
    }
}