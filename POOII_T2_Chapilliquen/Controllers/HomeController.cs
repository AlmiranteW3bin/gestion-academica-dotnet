using Microsoft.AspNetCore.Mvc;

namespace POOII_T2_Chapilliquen.Controllers
{
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}