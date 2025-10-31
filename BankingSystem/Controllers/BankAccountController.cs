using System;
using BankingSystem.Models;
using BankingSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Controllers
{ 
   public class BankAccountController : Controller
   {
       private readonly BankAccountService _bankAccountService;
        public BankAccountController(BankAccountService bankAccountService)
        {
            _bankAccountService = bankAccountService;
        }

       [HttpGet]

       public async Task<IActionResult> Index()
       {
           try
           {
               var accounts = await _bankAccountService.GetAllAccountsAsync();
               return View(accounts);
           }
           catch (Exception ex)
           {
               ViewBag.ErrorMessage = $"Error: {ex.Message}";
               return View(new List<BankAccount>());
           }
       }
        [HttpGet]
        public IActionResult Create()
        {
           return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BankAccount bankAccount)
        {
            if (bankAccount.Balance == 0)
            {
                ModelState.AddModelError("Balance", "The balance field is required.");
            }
            if (!ModelState.IsValid)
            {
                return View(bankAccount);
            }

            try
            {
                bankAccount.AccountNumber = new Random().Next(100000, 999999);
                await _bankAccountService.CreateAccountAsync(bankAccount);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "An error occurred while creating the account.");
                return View(bankAccount);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int accountNumber)
        {
            var account = await _bankAccountService.DetailsAsync(accountNumber);
            if (account == null)
            {
                return NotFound();
            }
            return View(account);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int accountNumber)
        {
            var account = (await _bankAccountService.GetAllAccountsAsync())
                          .FirstOrDefault(x => x.AccountNumber == accountNumber);
            if (account == null)
            {
                return NotFound();
            }
            return View(account);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int accountNumber)
        {
            await _bankAccountService.DeleteAccountAsync(accountNumber);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Deposit(int accountNumber)
        {
            var account = (await _bankAccountService.GetAllAccountsAsync())
                          .FirstOrDefault(x => x.AccountNumber == accountNumber);
            if (account == null)
            {
                return NotFound();
            }
            return View(account); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deposit(int accountNumber, TransactionDto input)
        {
            if (input.Amount <= 0)
            {
                ModelState.AddModelError("", "Deposit amount must be greater than zero.");
            }
            var success = await _bankAccountService.DepositAmountAsync(accountNumber, input.Amount);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Withdraw(int accountNumber)
        {
            var account = (await _bankAccountService.GetAllAccountsAsync())
                          .FirstOrDefault(x => x.AccountNumber == accountNumber);
            if (account == null)
            {
                return NotFound();
            }
            return View(account);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(int accountNumber, TransactionDto input)
        {
            if (input.Amount <= 0)
            {
                ModelState.AddModelError("", "Withdraw amount must be greater than zero.");
            }
            var success = await _bankAccountService.WithdrawAmountAsync(accountNumber, input.Amount);

            return RedirectToAction("Index");
        }


    }
}
