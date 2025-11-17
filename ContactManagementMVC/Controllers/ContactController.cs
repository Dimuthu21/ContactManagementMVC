using ContactManagementMVC.DAL;
using ContactManagementMVC.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace ContactManagementMVC.Controllers
{
    public class ContactController : Controller
    {
        private ContactRepository repo = new ContactRepository();

        public ActionResult Index()
        {
            List<Country> countries = repo.GetCountries();
            List<Contact> contacts = repo.GetContacts();

            ViewBag.Contacts = contacts;

            return View(countries);
        }

        // LOAD TABLE (AJAX)
        public JsonResult LoadContacts()
        {
            List<Contact> contacts = repo.GetContacts();
            return Json(contacts, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveContact(Contact c)
        {
            OperationResult result;

            if (c.ContactID == 0)
                result = repo.InsertContact(c);
            else
                result = repo.UpdateContact(c);

            if (result.Duplicate)
                return Json(new { success = false, duplicate = true });

            if (result.Conflict)
                return Json(new { success = false, conflict = true });

            return Json(new { success = true });
        }

        public JsonResult GetContact(int id)
        {
            Contact c = repo.GetContactById(id);

            return Json(new
            {
                c.ContactID,
                c.Name,
                c.Address,
                c.Tel,
                c.Mobile,
                c.Email,
                c.CountryID,
                c.Status,
                CountryName = c.CountryName,
                LastUpdated = c.LastUpdated.ToString("o")
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteContact(int id, string lastUpdated)
        {
            DateTime originalTime;

            if (!DateTime.TryParse(
                lastUpdated,
                null,
                System.Globalization.DateTimeStyles.RoundtripKind,
                out originalTime))
            {
                originalTime = DateTime.MinValue;
            }

            OperationResult result = repo.SoftDeleteContact(id, originalTime);

            if (result.Conflict)
                return Json(new { success = false, conflict = true });

            return Json(new { success = true });
        }
    }
}
