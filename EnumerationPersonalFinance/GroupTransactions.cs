namespace PersonalFinanceTracker
{
    public class GroupTransactions
    {
        public readonly TransactionType Type;
        public readonly decimal Total;
        public readonly List<Transaction> Transactions;

        public GroupTransactions(TransactionType type, decimal total, List<Transaction> transactions)
        {
            Type = type;
            Total = total;
            Transactions = transactions;
        }
    }
}
