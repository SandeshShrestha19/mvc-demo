using BankingSystem.Models;
using BankingSystem.Repositories;

public class BankAccountService
{
    private readonly BankAccountRepository _bankRepository;

    public BankAccountService(BankAccountRepository bankRepository)
    {
        _bankRepository = bankRepository;
    }

    public async Task CreateAccountAsync(BankAccount bankAccount)
    {
        await _bankRepository.CreateAccountRepo(bankAccount);
    }

    public async Task DeleteAccountAsync(int accountNumber)
    {
        await _bankRepository.DeleteAccountRepo(accountNumber);
    }

    public async Task<BankAccount> DetailsAsync(int accountNumber)
    {
        return await _bankRepository.DetailsRepo(accountNumber);

    }
    public async Task<List<BankAccount>> GetAllAccountsAsync()
    {
        return await _bankRepository.GetAllAccountsRepo();
    }

    public async Task<bool> DepositAmountAsync(int accountNumber, double amount)
    {
        return await _bankRepository.DepositAmountRepo(accountNumber, amount);
    }

    public async Task<bool> WithdrawAmountAsync(int accountNumber, double amount)
    {
        return await _bankRepository.WithdrawAmountRepo(accountNumber, amount);
    }

}
