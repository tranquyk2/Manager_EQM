using System.Text.Json;
using Manager_EQM.Models;

namespace Manager_EQM.Services
{
    public class JigManager
    {
        private readonly string _dataFilePath;
        private List<Jig> _jigs = new();

        public JigManager()
        {
            _dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "jigs.json");
            LoadFromJson();
        }

        public List<Jig> GetAll() => _jigs;

        public Jig? GetById(string id) => _jigs.FirstOrDefault(j => j.Id == id);

        public Jig? GetByLocation(string rack, int subRack, int level) 
            => _jigs.FirstOrDefault(j => j.Rack == rack && j.SubRack == subRack && j.Level == level);

        public void Add(Jig jig)
        {
            _jigs.Add(jig);
            SaveToJson();
        }

        public void Update(Jig jig)
        {
            var existing = GetById(jig.Id);
            if (existing != null)
            {
                existing.Name = jig.Name;
                existing.Quantity = jig.Quantity;
                existing.Rack = jig.Rack;
                existing.SubRack = jig.SubRack;
                existing.Level = jig.Level;
                existing.ImagePath = jig.ImagePath;
                SaveToJson();
            }
        }

        public void Delete(string id)
        {
            _jigs.RemoveAll(j => j.Id == id);
            SaveToJson();
        }

        public void SaveToJson()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_jigs, options);
                File.WriteAllText(_dataFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFromJson()
        {
            try
            {
                if (File.Exists(_dataFilePath))
                {
                    var json = File.ReadAllText(_dataFilePath);
                    _jigs = JsonSerializer.Deserialize<List<Jig>>(json) ?? new();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
