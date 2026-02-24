using System.Text.Json;
using Manager_EQM.Models;

namespace Manager_EQM.Services
{
    public class SpartPartManager
    {
        private readonly string _dataFilePath;
        private List<SparePart> _spareParts = new();

        public SpartPartManager()
        {
            _dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "spareParts.json");
            LoadFromJson();
        }

        public List<SparePart> GetAll() => _spareParts;

        public SparePart? GetById(string id) => _spareParts.FirstOrDefault(s => s.Id == id);

        public SparePart? GetByLocation(string location, int slot) 
            => _spareParts.FirstOrDefault(s => s.Location == location && s.Slot == slot);

        public void Add(SparePart sparePart)
        {
            _spareParts.Add(sparePart);
            SaveToJson();
        }

        public void Update(SparePart sparePart)
        {
            var existing = GetById(sparePart.Id);
            if (existing != null)
            {
                existing.Name = sparePart.Name;
                existing.Quantity = sparePart.Quantity;
                existing.Location = sparePart.Location;
                existing.Slot = sparePart.Slot;
                existing.ImagePath = sparePart.ImagePath;
                SaveToJson();
            }
        }

        public void Delete(string id)
        {
            _spareParts.RemoveAll(s => s.Id == id);
            SaveToJson();
        }

        public void SaveToJson()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_spareParts, options);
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
                    _spareParts = JsonSerializer.Deserialize<List<SparePart>>(json) ?? new();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
