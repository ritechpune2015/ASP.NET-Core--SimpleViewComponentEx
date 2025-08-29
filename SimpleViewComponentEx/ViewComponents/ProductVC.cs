using Microsoft.AspNetCore.Mvc;
using SimpleViewComponentEx.Models;

namespace SimpleViewComponentEx.ViewComponents
{
	public class ProductVC:ViewComponent
	{
		public IViewComponentResult Invoke()
		{ 
			Product product = new Product();
			return View("ProductInfo",product);
		}
	}
}
