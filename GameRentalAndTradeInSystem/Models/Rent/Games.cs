using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameRentalAndTradeInSystem.Models.Rent
{
	public class Games
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int GameId { get; set; }

		[DisplayName("Category")]
		public int CaytID { get; set; }
		public virtual Category Category { get; set; }
		public string CatName { get; set; }

		[Required(ErrorMessage ="Enter the name of the game!")]
		[DisplayName("Game")]
		public string GameName { get; set; }

		[Required(ErrorMessage ="Game description is required!")]
		[DisplayName("Description")]
		public string Desc { get; set; }

		[Required(ErrorMessage ="Enter the number of games this game requires")]
		[DisplayName("Points")]
		public int Gamepoints { get; set; }

		[DisplayName("Game Picture")]
		public byte[] GameImage { get; set; }

		ApplicationDbContext db = new ApplicationDbContext();

		public string GetCategory()
		{
			var cat = (from r in db.Categories where r.CaytID == CaytID select r.CatNamne).Single();
			return cat;
		}

	}
}