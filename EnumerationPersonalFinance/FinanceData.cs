using System.Text.Json.Serialization;

namespace PersonalFinanceTracker
{
    public class FinanceData
    {

        public readonly Purse[] Purses;
        public readonly Transaction[] Transactions;

        [JsonConstructor]
        public FinanceData(Purse[] purses, Transaction[] transactions)
        {
            Purses = purses;
            Transactions = transactions;
        }
    }
}
