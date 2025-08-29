namespace SimpleViewComponentEx.Models
{
	public class Product
	{
		public Int64 ProductID { get; set; }
		public string ProductName { get; set; }
		public string Mfgname { get; set; }
		public decimal Price { get; set; }

		public Product()
		{
			this.ProductID = 1;
			this.ProductName = "Mouse";
			this.Mfgname = "Intex";
			this.Price = 450;
		}
	}
}
