using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using GameRentalAndTradeInSystem.Models;
using GameRentalAndTradeInSystem.Models.Rent;
using Microsoft.AspNet.Identity;

namespace GameRentalAndTradeInSystem.Controllers.Rent
{
    public class RentalsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Rentals
        public ActionResult Index()
        {
            return View(db.Rentals.ToList());
        }

        // GET: Rentals/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Rental rental = db.Rentals.Find(id);
            if (rental == null)
            {
                return HttpNotFound();
            }
            return View(rental);
        }

        // GET: Rentals/Create
        public ActionResult Create(int? id)
        {
            Session["GameId"] = id;
            var game = db.Games.Find(id);

            TempData["GameName"] = game.GameName;
            TempData["CatName"] = game.CatName;
            TempData["Gamepoints"] = game.Gamepoints;

            var user = User.Identity.GetUserName();
            var customer = db.Customers.Where(g => g.Email == user).FirstOrDefault();

            TempData["FirstName"] = customer.FirstName;
            TempData["LastName"] = customer.LastName;
            TempData["Email"] = customer.Email;
            TempData["ContactNo"] = customer.ContactNo;

            return View();
        }

        // POST: Rentals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "RentId,GameId,GameName,category,Name,Surname,EmailAddress,ContactNo,rentalPoints,startDate,sDate,returnDate,rDate,rentStatus")] Rental rental)
        {
            var game = Session["GameId"];
            var games = db.Games.Find(game);
            rental.GameName = games.GameName;
            rental.category = games.CatName;
            rental.Picture = games.GameImage;
            rental.GameId = games.GameId;
            rental.GamePoints = games.Gamepoints;

            var user = User.Identity.GetUserName();
            var customer = db.Customers.Where(g=>g.Email==user).FirstOrDefault();

            rental.Name = customer.FirstName;
            rental.Surname = customer.LastName;
            rental.EmailAddress = customer.Email;
            rental.ContactNo = customer.ContactNo;
            if (ModelState.IsValid)
            {
				if (rental.startDate.Date < DateTime.Now.Date)
				{
                    ModelState.AddModelError(string.Empty, "Start date is invalid because it has passed");
                    return View(rental);
                }
                else if ((rental.startDate.DayOfWeek == DayOfWeek.Saturday) || (rental.startDate.DayOfWeek == DayOfWeek.Sunday))
                {
                    ModelState.AddModelError(string.Empty, "Pick-Ups are not allowed on weekends");
                    return View(rental);
                }

                else if (rental.returnDate.Date <= rental.startDate.Date)
                {
                    ModelState.AddModelError(string.Empty, "Return date has either passed or is the same as the start date");
                    return View(rental);
                }

                else if ((rental.returnDate.DayOfWeek == DayOfWeek.Saturday) || (rental.returnDate.DayOfWeek == DayOfWeek.Sunday))
                {
                    ModelState.AddModelError(string.Empty, "No returns allowed on weekends");
                    return View(rental);
                }
                else
				{

                    rental.RefNo = "Not yet provided";
                    rental.RentalCode = new Random().Next(1, 999999999);
                    rental.NumDays = rental.calcDays();
                    rental.rentalPoints = rental.calcTotal();
                    rental.sDate = rental.startDate.ToLongDateString();
                    rental.rDate = rental.returnDate.ToLongDateString();
                    rental.rentStatus = "Rental requested";
                    db.Rentals.Add(rental);
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }

            return View(rental);
        }

        // GET: Rentals/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Rental rental = db.Rentals.Find(id);
            if (rental == null)
            {
                return HttpNotFound();
            }
            return View(rental);
        }

        // POST: Rentals/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "RentId,GameId,GameName,category,Name,Surname,EmailAddress,ContactNo,rentalPoints,startDate,sDate,returnDate,rDate,rentStatus")] Rental rental)
        {
            if (ModelState.IsValid)
            {
                db.Entry(rental).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(rental);
        }

        // GET: Rentals/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Rental rental = db.Rentals.Find(id);
            if (rental == null)
            {
                return HttpNotFound();
            }
            return View(rental);
        }

        // POST: Rentals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Rental rental = db.Rentals.Find(id);
            db.Rentals.Remove(rental);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        // GET: Rentals/Delete/5
        public ActionResult Activate(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Rental rental = db.Rentals.Find(id);

            TempData["GameName"] = rental.GameName;
            TempData["GamePoints"] = rental.GamePoints;
            TempData["NumDays"] = rental.NumDays;
            TempData["rentalPoints"] = rental.rentalPoints;
            TempData["Name"] = rental.Name;
            TempData["EmailAddress"] = rental.EmailAddress;
            TempData["ContactNo"] = rental.ContactNo;
            TempData["sDate"] = rental.sDate;
            TempData["rDate"] = rental.rDate;
            TempData["Surname"] = rental.Surname;

            if (rental == null)
            {
                return HttpNotFound();
            }
            return View(rental);
        }

        [HttpPost]
        public ActionResult Activate(string PointId , int? id, Rental rentals)
		{
            var user = User.Identity.GetUserName();
            var customer = db.Customers.Where(b => b.Email == user).FirstOrDefault();
            var points = db.Credits.Where(m => m.Email == user).FirstOrDefault();
            var rental = db.Rentals.Where(m => m.RentId == id).FirstOrDefault();
			if (PointId != points.credID)
			{
                ModelState.AddModelError(string.Empty, "Invalid reference number!");
                return View(rentals);
			}
            else if (points.PointsCount < rental.rentalPoints)
            {
                ModelState.AddModelError(string.Empty, "Insufficient number of points on your table, please purchase more points!");
                return View(rentals);
            }
            else
			{
                points.PointsCount -= rental.rentalPoints;
                points.rentalCount += 1;
                rental.rentStatus = "Rental activated";

				string Gnam = rental.GameName;
				string letter = Gnam.Substring(0, 3);

				string nam = customer.FirstName;
				string Cletter = nam.Substring(0, 1);

				string GSnam = customer.LastName;
				string CSletter = GSnam.Substring(0, 1);

				rental.RefNo = letter + DateTime.Now.Year + Cletter + CSletter + new Random().Next(1, 9999);
                db.Entry(rental).State = EntityState.Modified;
                db.Entry(points).State = EntityState.Modified;
                db.SaveChanges();
				return RedirectToAction("Index", "Rentals");
			}
		}
    }
}
