using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using GameRentalAndTradeInSystem.Models;
using GameRentalAndTradeInSystem.Models.Points;
using GameRentalAndTradeInSystem.Models.Users;
using Microsoft.AspNet.Identity;

namespace GameRentalAndTradeInSystem.Controllers.Points
{
    public class BuyPointsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: BuyPoints
        public ActionResult Index()
        {
            return View(db.BuyPoints.ToList());
        }

        // GET: BuyPoints/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BuyPoint buyPoint = db.BuyPoints.Find(id);
            if (buyPoint == null)
            {
                return HttpNotFound();
            }
            return View(buyPoint);
        }

        // GET: BuyPoints/Create
        public ActionResult Create(int? id)
        {
            Session["packageID"] = id;
            var points = db.PointPackages.Find(id);
            TempData["NoOfPoints"] = points.NoOfPoints;
            TempData["price"] = points.price;

            var user = User.Identity.GetUserName();
            Customer customer = db.Customers.Where(d => d.Email == user).FirstOrDefault();

            TempData["FirstName"] = customer.FirstName;
            TempData["LastName"] = customer.LastName;
            TempData["Email"] = customer.Email;

            return View();
        }

        // POST: BuyPoints/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "buyID,FirstName,LastName,Email,PointNum,PointPrice")] BuyPoint buyPoint)
        {
            var user = User.Identity.GetUserName();
            var customer = db.BuyPoints.Where(d => d.Email == user).FirstOrDefault();

            var pack = Session["packageID"];
            var package = db.PointPackages.Find(pack);

            Customer guest = db.Customers.Where(d => d.Email == user).FirstOrDefault();


            if (ModelState.IsValid)
            {
                customer.FirstName = guest.FirstName;
                customer.LastName = guest.LastName;

                customer.PointPrice = package.price;
                customer.PointNum = package.NoOfPoints;

                db.Entry(customer).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Details", new { id = customer.buyID });
            }

            return View(buyPoint);
        }

        // GET: BuyPoints/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BuyPoint buyPoint = db.BuyPoints.Find(id);
            if (buyPoint == null)
            {
                return HttpNotFound();
            }
            return View(buyPoint);
        }

        // POST: BuyPoints/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "buyID,PointNum,PointPrice")] BuyPoint buyPoint)
        {
            if (ModelState.IsValid)
            {
                db.Entry(buyPoint).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(buyPoint);
        }

        // GET: BuyPoints/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BuyPoint buyPoint = db.BuyPoints.Find(id);
            if (buyPoint == null)
            {
                return HttpNotFound();
            }
            return View(buyPoint);
        }

        // POST: BuyPoints/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            BuyPoint buyPoint = db.BuyPoints.Find(id);
            db.BuyPoints.Remove(buyPoint);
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
    }
}
