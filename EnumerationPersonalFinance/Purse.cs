using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PersonalFinanceTracker
{
    public class Purse
    {
        public readonly int Id;
        public readonly string Name;
        public readonly string Currency;
        public readonly decimal OpeningBalance;
        public readonly List<Transaction> Transactions;
        public decimal  CurrentBalance => OpeningBalance +
                                           Transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount) -
                                           Transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        [JsonConstructor]
        public Purse(int id, string name, string currency, decimal openingBalance, List<Transaction> transactions)
        {
            Id = id;
            Name = name;
            Currency = currency;
            OpeningBalance = openingBalance;
            Transactions = transactions ?? [];
        }

        public void AddTransaction ( Transaction transaction)
        {
            if (transaction.Type == TransactionType.Expense && CurrentBalance - transaction.Amount >= 0 ||
                transaction.Type == TransactionType.Income)
            {
                Transactions.Add(transaction);
            }
            else
            {
                throw new InvalidOperationException("Баланс не может быть отрицательным.");
            }
        }

        public void AddTransactions(List<Transaction> transactions)
        {
            foreach (Transaction transaction in transactions)
            {
                AddTransaction(transaction); 
            }
        }

        public  List<Transaction> GetTopExpensesByMonth(int month)
        {
            return Transactions
                .Where(t => t.Type == TransactionType.Expense && t.Date.Month == month)
                .OrderByDescending(t => t.Amount).Take(3).ToList();
        }
    }
}
