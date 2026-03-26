using CsvHelper;
using System.Globalization;

namespace PortfolioAnalysis.Services
{
    public class CSVdatareader
    {
        public async Task<List<T>> GetRecordsFromCsvAsync<T>(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            var records = new List<T>();
            await foreach (var record in csv.GetRecordsAsync<T>())
            {
                records.Add(record);
            }

            return records;
        }
    }
}
