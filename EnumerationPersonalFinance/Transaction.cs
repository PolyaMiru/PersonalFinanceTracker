using System.Text.Json.Serialization;

namespace PersonalFinanceTracker
{
    public class Transaction
    {
        private decimal amount;
        public decimal Amount
        {
            get => amount;
            set => amount = value >= 0 ? value : throw new ArgumentException("Сумма не может быть отрицательной");
        }
        public readonly int Id;
        public readonly DateTime Date;
        public readonly TransactionType Type;
        public readonly string Description;
        public readonly int PurseId;

        [JsonConstructor]
        public Transaction(decimal amount, int id, DateTime date, TransactionType type, string description, int purseId)
        {
            Amount = amount;
            Id = id;
            Date = date;
            Type = type;
            Description = description;
            PurseId = purseId;
        }

        public override string ToString()
        {
            return $" {Id} | {Date.ToShortDateString()} | {Amount} | {Type} | {Description} ";
        }       
    }
}
