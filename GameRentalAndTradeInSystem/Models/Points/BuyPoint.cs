using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GameRentalAndTradeInSystem.Models.Points
{
	public class BuyPoint
	{
		[Key]
		public int buyID { get; set; }

		[Display(Name = "User Name")]
		public string FirstName { get; set; }

		[Display(Name = "User Surname")]
		public string LastName { get; set; }

		[Display(Name = "User Email")]
		public string Email { get; set; }

		[Required(ErrorMessage ="Please enter the amount of credits you want to purchase")]
		[Display(Name ="Number of points")]
		public int PointNum { get; set; }

		[Display(Name ="Credits price")]
		public double PointPrice { get; set; }

		//public double CalcCreditPrice()
		//{
		//	double price = 0.00;
		//	price = PointNum * 1.5;
		//	return price;
		//}

	}
}