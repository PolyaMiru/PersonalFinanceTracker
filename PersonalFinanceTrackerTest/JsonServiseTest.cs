using PersonalFinanceTracker;
using System.Text.Json;

namespace PersonalFinanceTrackerTest
{
    [TestClass]
    public class JsonServiseTest
    {
        private readonly string testFilePath = "test.json";

        [TestMethod]
        public void LoadData_WithExistingFile()
        {
            FinanceData testData = new
            (
                new Purse[]
                {
                    new(1, "Test", "USD", 1000m, [])
                },
                new Transaction[]
                {
                    new(100m, 1, DateTime.Now, TransactionType.Income, "", 1)
                }
            );

            JsonSerializerOptions options = new()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
                IncludeFields = true
            };

            File.WriteAllText(testFilePath, JsonSerializer.Serialize(testData, options));
            JsonService jsonService = new(testFilePath);
            FinanceData? result = jsonService.LoadData();

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Purses.Length);
            Assert.AreEqual(1, result.Transactions.Length);
            Assert.AreEqual("Test", result.Purses[0].Name);
            Assert.AreEqual(100m, result.Transactions[0].Amount);

            File.Delete(testFilePath);
        }

        [TestMethod]
        public void LoadData_WithNotExistingFile()
        {
            JsonService jsonService = new(testFilePath);
            FinanceData? result = jsonService.LoadData();

            Assert.IsNull(result);
        }

        [TestMethod]
        public void LoadDataTest_WithInvalidJsonFile()
        {
            File.WriteAllText(testFilePath, "{ invalid json }");

            JsonService jsonService = new(testFilePath);

            Assert.ThrowsException<JsonException >(() => jsonService.LoadData());

            File.Delete(testFilePath);
        }
    }
}
