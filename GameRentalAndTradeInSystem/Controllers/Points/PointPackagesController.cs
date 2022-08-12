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

namespace GameRentalAndTradeInSystem.Controllers.Points
{
    public class PointPackagesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: PointPackages
        public ActionResult Index()
        {
            return View(db.PointPackages.ToList());
        }

        // GET: PointPackages/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PointPackage pointPackage = db.PointPackages.Find(id);
            if (pointPackage == null)
            {
                return HttpNotFound();
            }
            return View(pointPackage);
        }

        // GET: PointPackages/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PointPackages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "packageID,NoOfPoints,price")] PointPackage pointPackage)
        {
            if (ModelState.IsValid)
            {
                db.PointPackages.Add(pointPackage);
                db.SaveChanges();
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(pointPackage);
        }

        // GET: PointPackages/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PointPackage pointPackage = db.PointPackages.Find(id);
            if (pointPackage == null)
            {
                return HttpNotFound();
            }
            return View(pointPackage);
        }

        // POST: PointPackages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "packageID,NoOfPoints,price")] PointPackage pointPackage)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pointPackage).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(pointPackage);
        }

        // GET: PointPackages/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PointPackage pointPackage = db.PointPackages.Find(id);
            if (pointPackage == null)
            {
                return HttpNotFound();
            }
            return View(pointPackage);
        }

        // POST: PointPackages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            PointPackage pointPackage = db.PointPackages.Find(id);
            db.PointPackages.Remove(pointPackage);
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
