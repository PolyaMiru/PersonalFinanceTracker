
using PersonalFinanceTracker;

namespace PersonalFinanceTrackerTest
{
    [TestClass]
    public class PurseTest
    {
        private Purse CreateTestPurse()
        {
            return new Purse(
                1,
                "Кошелек 1",
                "USD",
                1000m, 
                new List<Transaction>
                {
                    new(1000m, 1, new DateTime(2024, 1, 10), TransactionType.Income, "", 1),
                    new(200m, 1, new DateTime(2024, 1, 10), TransactionType.Expense, "", 1),
                    new(300m, 1, new DateTime(2024, 1, 10), TransactionType.Expense, "", 1),
                    new(400m, 1, new DateTime(2024, 1, 10), TransactionType.Expense, "", 1),
                    new(500m, 1, new DateTime(2024, 1, 10), TransactionType.Income, "", 1),
                    new(800m, 1, new DateTime(2024, 1, 10), TransactionType.Income, "", 1),
                    new(100m, 1, new DateTime(2024, 1, 10), TransactionType.Expense, "", 1)
                }
            );
        }

        [TestMethod]
        public void GetCurrentBalanceTest()
        {
            Purse purse = CreateTestPurse();

            decimal totalExpenses = 200 + 300 + 400 + 100;
            decimal totalIncome = 1000 + 800 + 500;

            decimal expense = purse.Transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            Assert.AreEqual(expense, totalExpenses);

            decimal income = purse.Transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            Assert.AreEqual(income, totalIncome);

            decimal result = purse.OpeningBalance + income - expense;
            Assert.AreEqual(purse. CurrentBalance, result);
        }

        [TestMethod]
        public void AddTransaction_WhenSufficientBalance()
        {
            Purse purse = CreateTestPurse();
            Transaction transaction = new( purse. CurrentBalance, 8, new DateTime(2024, 2, 10),  TransactionType.Expense, "", 1);
            int expected = purse.Transactions.Count + 1;
            purse.AddTransaction(transaction);

            Assert.AreEqual(expected, purse.Transactions.Count);
            Assert.AreEqual(0, purse. CurrentBalance);
        }

        [TestMethod]
        public void AddTransaction_WhenInsufficientBalance()
        {
            Purse purse = CreateTestPurse();
            Transaction transaction = new(purse. CurrentBalance + 1, 8, new DateTime(2024, 2, 10), TransactionType.Expense, "", 1);
            int expected = purse.Transactions.Count;
            decimal currentBalance = purse. CurrentBalance;
            
            Assert.ThrowsException<InvalidOperationException>(() => purse.AddTransaction(transaction));
            Assert.AreEqual(expected, purse.Transactions.Count);
            Assert.AreEqual(currentBalance, purse. CurrentBalance);
        }

        [TestMethod]
        public void AddTransaction_WithIncomeType()
        {
            Purse purse = CreateTestPurse();
            Transaction transaction = new( 1000, 8, new DateTime(2024, 2, 10), TransactionType.Income, "", 1);
            int expected = purse.Transactions.Count + 1;
            decimal currentBalance = purse. CurrentBalance;
            purse.AddTransaction(transaction);

            Assert.AreEqual(expected, purse.Transactions.Count);
            Assert.AreEqual(currentBalance + 1000, purse. CurrentBalance);
        }

        [TestMethod]
        public void AddTransaction_WithExpenseType()
        {
            Purse purse = CreateTestPurse();
            Transaction transaction = new(300, 8, new DateTime(2024, 2, 10), TransactionType.Expense, "", 1);
            int expected = purse.Transactions.Count + 1;
            decimal currentBalance = purse. CurrentBalance;
            purse.AddTransaction(transaction);

            Assert.AreEqual(expected, purse.Transactions.Count);
            Assert.AreEqual(currentBalance - 300, purse. CurrentBalance);
        }

        [TestMethod]
        public void GetTopExpensesByMonthTest()
        {
            Purse purse = CreateTestPurse();
            List<Transaction> topExpenses = purse.GetTopExpensesByMonth(1);

            Assert.AreEqual(3, topExpenses.Count);
            Assert.AreEqual(400m, topExpenses[0].Amount);
            Assert.AreEqual(300m, topExpenses[1].Amount);
            Assert.AreEqual(200m, topExpenses[2].Amount);
        }

        [TestMethod]
        public void GetTopExpensesByMonth_WithNoExpensesInMonth()
        {
            Purse purse = CreateTestPurse();
            List<Transaction> topExpenses = purse.GetTopExpensesByMonth(3);

            Assert.AreEqual(0, topExpenses.Count);
        }
    }
}
