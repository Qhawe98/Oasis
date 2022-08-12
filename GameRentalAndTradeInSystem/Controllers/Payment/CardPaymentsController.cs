using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using GameRentalAndTradeInSystem.Models;
using GameRentalAndTradeInSystem.Models.Payment;

namespace GameRentalAndTradeInSystem.Controllers.Payment
{
    public class CardPaymentsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: CardPayments
        public ActionResult Index()
        {
            return View(db.CardPayments.ToList());
        }

        // GET: CardPayments/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CardPayment cardPayment = db.CardPayments.Find(id);
            if (cardPayment == null)
            {
                return HttpNotFound();
            }
            return View(cardPayment);
        }

        // GET: CardPayments/Create
        public ActionResult Create(string id)
        {

            //var user = User.Identity.GetUserName();
            //var guest = db.Customers.Where(b => b.Email == user).FirstOrDefault();
            //TempData["Email"] = guest.Email;
            //TempData["FirstName"] = guest.FirstName;
            return View();
        }

        // POST: CardPayments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PaymentID,UserName,UserEmail,InvoiceNo,CardHolder,CardNo,ExpDate,CardCVV,PostalCode,DatePaid,AmtPaid")] CardPayment cardPayment)
        {

            var user = User.Identity.GetUserName();
            var customer = db.Customers.Where(d => d.Email == user).FirstOrDefault();
            cardPayment.CustomerID = customer.CustomerID;
            cardPayment.UserName = cardPayment.GetUserNames();
            cardPayment.UserEmail = cardPayment.GetUserEmails();
            cardPayment.DatePaid = DateTime.Now.ToLongDateString();

            var cred=db.Credits.Where(b=>b.Email==customer.Email).FirstOrDefault();

			var buy = db.BuyPoints.Where(b=>b.Email==customer.Email).FirstOrDefault();
			cardPayment.buyID = buy.buyID;

			string str = cardPayment.CardNo;
            string lastChar = str.Substring(str.Length - 4);
            cardPayment.CardNo = "***"+lastChar;

            if (ModelState.IsValid)
            {
                cardPayment.ExpDate = cardPayment.GetExpDate();
                cardPayment.PointsBought = cardPayment.GetNumPoints();
                cardPayment.AmtPaid = cardPayment.GetPointsPrice();
                cred.PointsCount += cardPayment.GetNumPoints();
                db.Entry(cred).State = EntityState.Modified;
                db.CardPayments.Add(cardPayment);
                db.SaveChanges();
                return RedirectToAction("PaymentSuccess", new {id=cardPayment.PaymentID});
            }

            return View(cardPayment);
        }


        public ActionResult PaymentSuccess(int? id)
        {
            Session["CustomerID"] = id;
            var user = User.Identity.GetUserName();
            var customer = db.Customers.Where(d => d.Email == user).FirstOrDefault();
            TempData["FirstName"] = customer.FirstName;
            return View();
        }

        // GET: CardPayments/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CardPayment cardPayment = db.CardPayments.Find(id);
            if (cardPayment == null)
            {
                return HttpNotFound();
            }
            return View(cardPayment);
        }

        // POST: CardPayments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PaymentID,UserName,UserEmail,InvoiceNo,CardHolder,CardNo,ExpDate,CardCVV,PostalCode,DatePaid,AmtPaid")] CardPayment cardPayment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cardPayment).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cardPayment);
        }

        // GET: CardPayments/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CardPayment cardPayment = db.CardPayments.Find(id);
            if (cardPayment == null)
            {
                return HttpNotFound();
            }
            return View(cardPayment);
        }

        // POST: CardPayments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CardPayment cardPayment = db.CardPayments.Find(id);
            db.CardPayments.Remove(cardPayment);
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
