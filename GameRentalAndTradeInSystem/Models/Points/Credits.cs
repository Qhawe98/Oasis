using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GameRentalAndTradeInSystem.Models.Points
{
	public class Credits
	{
		[Key]
		public string credID { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public int PointsCount { get; set; }
		public int rentalCount { get; set; }
		public string customerStatus { get; set; }

	}
}