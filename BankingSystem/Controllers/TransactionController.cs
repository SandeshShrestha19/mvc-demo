using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BankingSystem.Models;

namespace BankingSystem.Controllers
{
    public class TransactionController : Controller
    {
        private static List<Transaction> _transactions = new List<Transaction>();
        private static int _transactionCounter = 1;

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Transaction transaction)
        {
            if (!ModelState.IsValid)
            {
                return View(transaction);
            }

            transaction.Id = _transactionCounter++;
            transaction.DateTime = DateTime.Now;

            _transactions.Add(transaction);

            ViewBag.Message = "Transaction added successfully!";
            return View();
        }

        public IActionResult Index()
        {
            return View(_transactions);
        }

        // GET: TransactionController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TransactionController/Delete/5
        public IActionResult Delete(int id)
        {
            return View();
        }

        // POST: TransactionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
