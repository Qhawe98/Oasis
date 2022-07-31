using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GameRentalAndTradeInSystem.Models.Payment
{
	public class CardPayment
	{
		[Key]
		[Display(Name ="Payment ID")]
		public int PaymentID { get; set; }
		public int buyID { get; set; }
		public string CustomerID { get; set; }


		[Display(Name = "User Name")]
		public string UserName { get; set; }

		[Display(Name = "User Email")]
		public string UserEmail { get; set; }

		[Display(Name = "Invoice Number")]
		public string InvoiceNo { get; set; }

		[Display(Name = "Card Holder Name")]
		public string CardHolder { get; set; }

		[Display(Name = "Card Number")]
		public string CardNo { get; set; }

		[Display(Name = "Expiry Date")]
		public string ExpMM { get; set; }

		[Display(Name = "Expiry Date")]
		public string ExpYY { get; set; }

		[Display(Name = "Expiry Date")]
		public string ExpDate { get; set; }

		[Display(Name = "CVV")]
		[StringLength(3, MinimumLength = 3, ErrorMessage = "The {0} must be at least {1} characters long.")]
		[DataType(DataType.Password)]
		public string CardCVV { get; set; }

		[Display(Name = "Postal Code")]
		[StringLength(10, MinimumLength = 0, ErrorMessage = "The {0} must be at least {1} characters long.")]
		public string PostalCode { get; set; }

		[Display(Name = "Date Paid")]
		public string DatePaid { get; set; }

		[Display(Name = "Amount Paid")]
		public double AmtPaid { get; set; }

		[Display(Name = "Points bought")]
		public int PointsBought { get; set; }


		ApplicationDbContext db = new ApplicationDbContext();

		public int GetNumPoints()
		{
			int Points = (from r in db.BuyPoints where r.buyID == buyID select r.PointNum).Single();
			return Points;
		}
		public double GetPointsPrice()
		{
			double Points = (from r in db.BuyPoints where r.buyID == buyID select r.PointPrice).Single();
			return Points;
		}


		public string GetUserNames()
		{
			string Points = (from r in db.Customers where r.CustomerID == CustomerID select r.FirstName).Single();
			return Points;
		}

		public string GetUserEmails()
		{
			string Points = (from r in db.Customers where r.CustomerID == CustomerID select r.Email).Single();
			return Points;
		}

		public string GetExpDate()
		{
			return ExpMM +"/"+ ExpYY;
		}
	}
}