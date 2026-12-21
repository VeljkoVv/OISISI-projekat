using SajamKnjiga.Model;
using SajamKnjiga.Serialization;

namespace SajamKnjiga.Storage
{
    public class FileStorage<T> where T : ISerializable, new()
    {
        private static readonly string DataFolder = FindDataFolder();

        private readonly string _filePath;
        private readonly Serializer<T> _serializer = new Serializer<T>();

        public FileStorage(string fileName)
        {
            _filePath = Path.Combine(DataFolder, fileName);
        }

        private static string FindDataFolder()
        {
            DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

            while (directory != null)
            {
                if (Directory.Exists(Path.Combine(directory.FullName, "SajamKnjiga.Core")))
                {
                    return Path.Combine(directory.FullName, "Data");
                }

                directory = directory.Parent;
            }

            return Path.Combine(AppContext.BaseDirectory, "Data");
        }

        public List<T> Load()
        {
            if (!File.Exists(_filePath))
                return new List<T>();

            return _serializer.FromCSV(File.ReadAllLines(_filePath));
        }

        public void Save(List<T> entities)
        {
            Directory.CreateDirectory(DataFolder);
            File.WriteAllLines(_filePath, _serializer.ToCSV(entities));
        }
    }
}
