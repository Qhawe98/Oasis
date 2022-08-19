using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GameRentalAndTradeInSystem.Models.Rent
{
	public class Rental
	{
        [Key]
        public int RentId { get; set; }
        public int RentalCode { get; set; }

        [Display(Name = "Reference No.")]
        public string RefNo { get; set; }

        [Display(Name = "Game ID")]
        public int GameId { get; set; }

        [Display(Name = "Game name")]
        public string GameName { get; set; }

        [Display(Name = "Category")]
        public string category { get; set; }

        public byte[] Picture { get; set; }

        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Surname")]
        public string Surname { get; set; }

        [Display(Name = "Email")]
        public string EmailAddress { get; set; }

        [Display(Name = "Mobile No.")]
        public string ContactNo { get; set; }

		public int GamePoints { get; set; }

		[Display(Name = "Rental Points")]
        public int rentalPoints { get; set; }

        [Display(Name = "Start date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime startDate { get; set; }
        public string sDate { get; set; }

        [Display(Name = "Return date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime returnDate { get; set; }
        public string rDate { get; set; }

		public int NumDays { get; set; }

		[Display(Name = "Rental Status")]
        public string rentStatus { get; set; }

        public int calcDays()
        {
            return returnDate.Date.Day - startDate.Date.Day;
        }

        public int calcTotal()
        {
            return GamePoints * calcDays();
        }
    }
}