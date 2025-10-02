namespace PersonalFinanceTracker
{
    public static class FinanceReportGenerator
    {
        public static void PrintTransactionsByMonth(int month, Transaction[] transactions)
        {
            IEnumerable<GroupTransactions> groupedTransactions = transactions
                .Where(t => t.Date.Month == month)
                .GroupBy(t => t.Type)
                .OrderByDescending(g => g.Sum(t => t.Amount))
                .Select(g => new GroupTransactions
                (   
                   g.Key,
                   g.Sum(t => t.Amount),
                   g.OrderBy(t => t.Date).ToList())
                );

            foreach (GroupTransactions group in groupedTransactions)
            {
                Console.WriteLine($"\n{group.Type} Общая сумма: {group.Total}");
                Console.WriteLine(" Id | Date | Amount | Type | Description ");
                foreach (Transaction transaction in group.Transactions)
                {
                    Console.WriteLine(transaction.ToString());
                }
            }
        }

        public static void PrintTop3ExpensesByMonth(int month, Purse[] purses)
        {
            foreach (Purse purse in purses)
            {
                Console.WriteLine($"\nКошелек номер {purse.Id}");
                Console.WriteLine(" Id | Date | Amount | Type | Description ");
                foreach (Transaction transaction in purse.GetTopExpensesByMonth(month))
                {
                    Console.WriteLine(transaction.ToString());
                }
            }
        }
    }
}
