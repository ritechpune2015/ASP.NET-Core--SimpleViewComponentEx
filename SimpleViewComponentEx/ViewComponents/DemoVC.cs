using Microsoft.AspNetCore.Mvc;

namespace SimpleViewComponentEx.ViewComponents
{
	public class DemoVC:ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			//what ever logic that you want to write. 

			return View(); //default.cshtml
			//return View("nameofview");
		}
	}
}
