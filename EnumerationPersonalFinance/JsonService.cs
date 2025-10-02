using System.Text.Json;
using System.Text.Json.Serialization;

namespace PersonalFinanceTracker
{
    public class JsonService
    {
        private readonly string filePath;
        public JsonService() : this("data.json") { }
        public JsonService(string filePath) => this.filePath = filePath;

        public FinanceData? LoadData()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    JsonSerializerOptions options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        Converters = { new JsonStringEnumConverter() },
                        IncludeFields = true
                    };
                    FinanceData? data = JsonSerializer.Deserialize<FinanceData>(json, options);
                    if (data != null)
                    {
                        foreach (Purse purse in data.Purses)
                        {
                            purse.AddTransactions(data.Transactions.Where(t => t.PurseId == purse.Id).ToList());
                        }
                    }
                    return data;
                }
                return null;
            }
            catch (JsonException ) {
                Console.WriteLine($"Ошибка загрузки данных");
                throw;
            }
        }
    }
}
