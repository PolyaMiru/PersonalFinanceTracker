namespace PersonalFinanceTracker
{
    internal static class Program
    {
        public static void Main()
        {
            const int minMonth = 1;
            const int maxMonth = 12;
            JsonService jsonService = new();
            FinanceData? data = jsonService.LoadData();
            if (data != null) {

                Purse[] purses = data.Purses;
                Transaction[] transactions = data.Transactions;

                Console.WriteLine("Выберете номер месяца:\n1 январь\n2 февраль\n3 март\n4 апрель\n5 май\n6 июнь\n7 июль\n8 август\n9 сентябрь\n10 октябрь\n11 ноябрь\n12 декабрь");
                int month;
                while (!int.TryParse(Console.ReadLine(), out month) && month < minMonth || month > maxMonth)
                {
                    Console.WriteLine($"Неверный формат ввода");
                }
                Console.WriteLine($"Месяц {month}");

                FinanceReportGenerator.PrintTransactionsByMonth(month, transactions);
                FinanceReportGenerator.PrintTop3ExpensesByMonth(month, purses);
            }     
        }
    }
}
