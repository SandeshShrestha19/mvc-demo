using BankingSystem.Models;
using Npgsql;
using Dapper;

namespace BankingSystem.Repositories
{
    public class BankAccountRepository
    {
        private readonly string _connectionString;

        public BankAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task CreateAccountRepo(BankAccount bankAccount)
        {
            var query = @"INSERT INTO account_info (""account_number"", ""account_holder_name"", ""balance"") 
                      VALUES (@AccountNumber, @HolderName, @Balance)";

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(query, bankAccount);
            }
        }

        public async Task DeleteAccountRepo(int accountNumber)
        {
            var query = @"DELETE FROM account_info
                          where account_number = @AccountNumber";

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(query, new
                {
                    AccountNumber = accountNumber
                }) ;
            }
        }

        public async Task<BankAccount> DetailsRepo(int accountNumber)
        {
            var query = @"SELECT 
                    ""account_number"" AS ""AccountNumber"", 
                    ""account_holder_name"" AS ""HolderName"", 
                    ""balance"" AS ""Balance""
                        FROM account_info
                      WHERE ""account_number"" = @AccountNumber";

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                return await connection.QueryFirstOrDefaultAsync<BankAccount>(query, new { AccountNumber = accountNumber });
            }
        }

        public async Task<bool> WithdrawAmountRepo(int accountNumber, double amount)
        {
            var query = @"UPDATE account_info SET balance = balance - @Amount WHERE account_number = @AccountNumber";

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var affectedRows = await connection.ExecuteAsync(query, new
                {
                    AccountNumber = accountNumber,
                    Amount = amount
                });
                return affectedRows > 0;
            }
        }

        public async Task<bool> DepositAmountRepo(int accountNumber, double amount)
        {
            var query = @"UPDATE account_info SET balance = balance + @Amount WHERE account_number = @AccountNumber";

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var affectedRows = await connection.ExecuteAsync(query, new
                {
                    AccountNumber = accountNumber,
                    Amount = amount
                });
                return affectedRows > 0;
            }
        }

        public async Task<List<BankAccount>> GetAllAccountsRepo()
        {
            var query = @"SELECT 
                    ""account_number"" AS ""AccountNumber"", 
                    ""account_holder_name"" AS ""HolderName"", 
                    ""balance"" AS ""Balance""
                        FROM account_info";

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var accounts = await connection.QueryAsync<BankAccount>(query);
                return accounts.ToList();
            }
        }
    }
}
