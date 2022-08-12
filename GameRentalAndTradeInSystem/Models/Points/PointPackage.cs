using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GameRentalAndTradeInSystem.Models.Points
{
	public class PointPackage
	{
		[Key]
		public int packageID { get; set; }

		[DisplayName("Number of points")]
		public int NoOfPoints { get; set; }

		[DisplayName("Price")]
		public double price { get; set; } = 0.00;
	}
}