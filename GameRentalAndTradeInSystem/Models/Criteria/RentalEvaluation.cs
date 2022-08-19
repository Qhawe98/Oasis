using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GameRentalAndTradeInSystem.Models.Criteria
{
	public class RentalEvaluation
	{
		[Key]
		public int eveID { get; set; }
		public int catID { get; set; }

		public virtual RentalEvaluationCatagory RentalEvaluationCatagory { get; set; }

		[Display(Name = "Category")]
		public string catName { get; set; }

		public string criteria { get; set; }

		[DisplayName("% of damages")]
		public double DamagePerc { get; set; }

		[DisplayName("% of rental points")]
		public double PointsPerc{ get; set; }

		public double ConvDamPer()
		{
			return DamagePerc / 100.0;
		}

		public double ConvRentPer()
		{
			return PointsPerc / 100.0;
		}

	}

	public class RentalEvaluationCatagory
	{
		[Key]
		public int catID { get; set; }

		[Display(Name="Category")]
		public string catName { get; set; }


		public double totalPerc { get; set; }
	}
}