using SalesAnalysis.Data.Interfaces;

namespace SalesAnalysis.Data.Persistence.Repository
{
    public class FileReadRepository<TCsv> : IFileReaderRepository<TCsv> where TCsv : class
    {
        public async Task<IEnumerable<TCsv>> ReadFileAsync(string filePath)
        {
            try
            {
                var lines = await File.ReadAllLinesAsync(filePath);
                var data = lines.Skip(1).Select(line => MapToObject(line)).ToList();
                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Enumerable.Empty<TCsv>();
            }
        }

        private TCsv MapToObject(string line)
        {
            var values = line.Split(',');
            var obj = Activator.CreateInstance<TCsv>();
            var props = typeof(TCsv).GetProperties();

            for (int i = 0; i < props.Length && i < values.Length; i++)
            {
                try
                {
                    var value = Convert.ChangeType(values[i], props[i].PropertyType);
                    props[i].SetValue(obj, value);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
            return obj;
        }

    }
}
