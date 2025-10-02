using PersonalFinanceTracker;

namespace PersonalFinanceTrackerTest
{
    [TestClass]
    public class TransactionTest
    {
        [TestMethod]
        public void NewTransaction_WithValidAmount()
        {
            Transaction transaction = new(1000m, 1, new DateTime(2024, 1, 10), TransactionType.Income, "", 1);
            Assert.IsNotNull(transaction);
        }

        [TestMethod]
        public void NewTransaction_WithNegativeAmount()
        {
            Assert.ThrowsException<ArgumentException>(() => new Transaction(-1000m, 1, new DateTime(2024, 1, 10), TransactionType.Income, "", 1));
        }

        [TestMethod]
        public void NewTransaction_WithZeroAmount()
        {
            Assert.ThrowsException<ArgumentException>(() => new Transaction(-1000m, 1, new DateTime(2024, 1, 10), TransactionType.Income, "", 1));
        }
    }
}
