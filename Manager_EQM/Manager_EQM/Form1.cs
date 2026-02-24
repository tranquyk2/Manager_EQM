using Manager_EQM.Models;
using Manager_EQM.Services;
using Manager_EQM.Forms;
using System.Linq;

namespace Manager_EQM
{
    public partial class Form1 : Form
    {
        private SpartPartManager _sparePartManager = new();
        private JigManager _jigManager = new();
        private Dictionary<string, Button> _locationButtons = new();
        private Dictionary<string, Button> _jigLocationButtons = new();
        private Dictionary<string, Button[]> _jigLevelButtons = new(); // Store 4 level buttons for each location
        private SparePart? _currentSelectedPart;
        private Jig? _currentSelectedJig;
        
        // Lưu vị trí đã chọn để tái sử dụng
        private string? _selectedSparePartLocation;
        private int _selectedSparePartSlot;
        private string? _selectedJigRack;
        private int _selectedJigSubRack;
        private int _selectedJigLevel;

        public Form1()
        {
            InitializeComponent();

            // Set form styling
            this.BackColor = Color.FromArgb(250, 250, 250);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.Text = "📦 Manager EQM";
            this.Icon = SystemIcons.Application;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1320, 860);

            InitializeLocationButtons();
            InitializeJigLocationButtons();
            LoadSparePartData();
            LoadJigData();

            // Hook events cho buttons Spare Part
            button153.Click += button153_Click;  // Thêm sản phẩm
            button154.Click += button154_Click;  // Sửa sản phẩm
            button155.Click += button155_Click;  // Xóa sản phẩm
            button152.Click += button152_Click;  // Tìm sản phẩm

            // Hook events cho buttons JIG
            button3.Click += button3_Click;  // Thêm JIG
            button2.Click += button2_Click;  // Sửa JIG
            button1.Click += button1_Click;  // Xóa JIG
            button4.Click += button4_Click;  // Tìm kiếm JIG

            // Hook event cho textBox tìm kiếm Spare Part - nhấn Enter để tìm
            textBox5.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    button152_Click(null, EventArgs.Empty);
                }
            };

            // Hook event cho textBox tìm kiếm JIG - nhấn Enter để tìm
            textBox1.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    button4_Click(null, EventArgs.Empty);
                }
            };
        }

        private void InitializeLocationButtons()
        {

            string[] locations = { "A1", "A2", "B1", "B2", "C1", "C2" };
            int[] panelIndices = { 1, 2, 3, 4, 5, 6 };

            for (int locIdx = 0; locIdx < locations.Length; locIdx++)
            {
                string location = locations[locIdx];
                int panelIndex = panelIndices[locIdx];

                for (int i = 0; i < 25; i++)
                {
                    var btn = GetButtonByIndex(panelIndex, i);
                    if (btn != null)
                    {

                        int col = i / 5;
                        int row = i % 5;
                        int slot = (col + 1) + (row * 5);

                        string locationKey = $"{location}:{slot}";
                        _locationButtons[locationKey] = btn;


                        btn.Click -= LocationButton_Click;
                        btn.Click += LocationButton_Click;
                    }
                }
            }
        }

        private void InitializeJigLocationButtons()
        {
            // Create dynamic UI: 4x4 grid of location panels, each with 4 level buttons
            // Layout: Racks (A, B, C, D) từ trái qua phải, Sub-Racks (4, 3, 2, 1) từ trên xuống
            groupBox2.Controls.Clear();
            
            var racks = new[] { "A", "B", "C", "D" };
            var subRacksReversed = new[] { 4, 3, 2, 1 };  // Từ trên xuống
            int panelWidth = 110;
            int panelHeight = 140;
            int startY = 25;
            int spacing = 5;
            
            // Tính startX để căn giữa
            int gridTotalWidth = 4 * (panelWidth + spacing) + spacing;
            int availableWidth = groupBox2.Width > 0 ? groupBox2.Width : 600;
            int startX = Math.Max(10, (availableWidth - gridTotalWidth) / 2);

            int col = 0;
            
            foreach (var rack in racks)  // Cột từ trái qua phải: A, B, C, D
            {
                int row = 0;
                foreach (var subRack in subRacksReversed)  // Hàng từ trên xuống: 4, 3, 2, 1
                {
                    // Create a panel for each location (A4, A3, A2, A1, B4, etc.)
                    var locationPanel = new Panel
                    {
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = Color.White,
                        Location = new Point(startX + col * (panelWidth + spacing), startY + row * (panelHeight + spacing)),
                        Size = new Size(panelWidth, panelHeight)
                    };

                    // Add location label
                    var locationLabel = new Label
                    {
                        Text = $"{rack}{subRack}",
                        Location = new Point(5, 5),
                        Size = new Size(100, 20),
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(33, 150, 243),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    locationPanel.Controls.Add(locationLabel);

                    // Create 4 level buttons for this location (từ tầng 4 trên cùng xuống tầng 1 dưới cùng)
                    Button[] levelButtons = new Button[4];
                    string locationKey = $"{rack}:{subRack}";

                    for (int level = 4; level >= 1; level--)
                    {
                        var levelBtn = new Button
                        {
                            Text = $"L{level}",
                            Location = new Point(5, 25 + (4 - level) * 27),
                            Size = new Size(100, 25),
                            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                            BackColor = SystemColors.Control,
                            Tag = $"{rack}:{subRack}:{level}",
                            Cursor = Cursors.Hand,
                            FlatStyle = FlatStyle.Flat
                        };

                        levelBtn.Click += (s, e) => JigLevelButton_Click(levelBtn);
                        levelButtons[level - 1] = levelBtn;
                        locationPanel.Controls.Add(levelBtn);
                    }

                    _jigLevelButtons[locationKey] = levelButtons;
                    groupBox2.Controls.Add(locationPanel);
                    
                    row++;
                }
                col++;
            }

            groupBox2.Size = new Size(startX + 4 * (panelWidth + spacing) + 10, startY + 4 * (panelHeight + spacing) + 10);
        }

        private string GetA1ButtonName(int buttonIndex)
        {
            int col = buttonIndex / 5;
            int row = buttonIndex % 5;
            int slotNumber = (col + 1) + (row * 5);
            return $"btnA1_{slotNumber}";
        }

        private int GetButtonNumberFromIndex(int baseButtonNumber, int buttonIndex)
        {
            return baseButtonNumber + buttonIndex;
        }

        private Button? GetButtonByIndex(int panelIndex, int buttonIndex)
        {
            string? buttonName = panelIndex switch
            {
                1 => GetA1ButtonName(buttonIndex),
                2 => $"button{GetButtonNumberFromIndex(27, buttonIndex)}",
                3 => $"button{GetButtonNumberFromIndex(52, buttonIndex)}",
                4 => $"button{GetButtonNumberFromIndex(77, buttonIndex)}",
                5 => $"button{GetButtonNumberFromIndex(102, buttonIndex)}",
                6 => $"button{GetButtonNumberFromIndex(127, buttonIndex)}",
                _ => null
            };

            if (string.IsNullOrEmpty(buttonName)) return null;

            try
            {
                var field = this.GetType().GetField(buttonName, 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                return field?.GetValue(this) as Button;
            }
            catch
            {
                return null;
            }
        }

        private void LoadSparePartData()
        {
            ResetAllButtons();
            RefreshButtonDisplay();
        }

        private void LoadJigData()
        {
            ResetJigButtons();
            RefreshJigButtonDisplay();
        }

        private void ResetAllButtons()
        {
            foreach (var btn in _locationButtons.Values)
            {
                btn.BackColor = SystemColors.Control;
                btn.FlatAppearance.BorderColor = Color.Black;
                btn.FlatAppearance.BorderSize = 1;
            }
        }

        private void ResetJigButtons()
        {
            foreach (var levelButtons in _jigLevelButtons.Values)
            {
                foreach (var btn in levelButtons)
                {
                    btn.BackColor = SystemColors.Control;
                    btn.ForeColor = SystemColors.ControlText;
                    btn.Font = new Font(btn.Font.FontFamily, btn.Font.Size, FontStyle.Regular);
                }
            }
        }

        private void RefreshButtonDisplay()
        {
            // Reset tất cả ô trước
            ResetAllButtons();

            // Color all occupied locations with light green
            var allParts = _sparePartManager.GetAll();
            foreach (var part in allParts)
            {
                string locationKey = $"{part.Location}:{part.Slot}";
                if (_locationButtons.TryGetValue(locationKey, out var btn))
                {
                    btn.BackColor = Color.LightGreen;
                    btn.ForeColor = Color.DarkGreen;
                    btn.Font = new Font(btn.Font, FontStyle.Bold);
                }
            }
        }

        private void RefreshJigButtonDisplay()
        {
            // Reset tất cả level buttons
            ResetJigButtons();

            // Tô xanh các button tầng có JIG
            var allJigs = _jigManager.GetAll();
            
            foreach (var jig in allJigs)
            {
                string locationKey = $"{jig.Rack}:{jig.SubRack}";
                if (_jigLevelButtons.TryGetValue(locationKey, out var levelButtons))
                {
                    // Tô xanh button tầng này
                    if (jig.Level >= 1 && jig.Level <= 4)
                    {
                        var btn = levelButtons[jig.Level - 1];
                        btn.BackColor = Color.LightGreen;
                        btn.ForeColor = Color.DarkGreen;
                        btn.Font = new Font(btn.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private void LocationButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                var locationKey = _locationButtons.FirstOrDefault(x => x.Value == btn).Key;
                if (!string.IsNullOrEmpty(locationKey))
                {
                    var parts = locationKey.Split(':');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int slot))
                    {
                        string location = parts[0];

                        // Lưu vị trí đã chọn
                        _selectedSparePartLocation = location;
                        _selectedSparePartSlot = slot;

                        // Sáng ô được nhấp
                        HighlightLocation(location, slot);

                        var part = _sparePartManager.GetByLocation(location, slot);
                        if (part != null)
                        {
                            DisplayPartInfo(part);
                        }
                        else
                        {
                            MessageBox.Show($"Không có sản phẩm tại vị trí {location} slot {slot}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearPartInfo();
                        }
                    }
                }
            }
        }

        private void DisplayPartInfo(SparePart part)
        {
            _currentSelectedPart = part;
            textBox2.Text = part.Name;
            textBox3.Text = part.Quantity.ToString();
            textBox4.Text = $"{part.Location}:{part.Slot}";

            if (!string.IsNullOrEmpty(part.ImagePath) && File.Exists(part.ImagePath))
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(part.ImagePath);
                }
                catch
                {
                    pictureBox1.Image = null;
                }
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void ClearPartInfo()
        {
            _currentSelectedPart = null;
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            pictureBox1.Image = null;
        }

        private void button153_Click(object? sender, EventArgs e)
        {
            using (var form = new AddSpartPartForm())
            {
                // Nếu có vị trí đã chọn, tự động chọn nó trong form
                if (_selectedSparePartLocation != null)
                {
                    form.SetSelection(_selectedSparePartLocation, _selectedSparePartSlot);
                }

                if (form.ShowDialog() == DialogResult.OK)
                {
                    var existingPart = _sparePartManager.GetByLocation(form.Location, form.Slot);
                    if (existingPart != null)
                    {
                        MessageBox.Show($"Vị trí {form.Location}:{form.Slot} đã có sản phẩm '{existingPart.Name}'!\nChỉ có thể sửa hoặc xóa sản phẩm này.",
                            "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newPart = new SparePart
                    {
                        Name = form.ProductName,
                        Quantity = form.Quantity,
                        Location = form.Location,
                        Slot = form.Slot,
                        ImagePath = form.ImagePath
                    };

                    _sparePartManager.Add(newPart);
                    LoadSparePartData();
                    HighlightLocation(newPart.Location, newPart.Slot);
                    DisplayPartInfo(newPart);
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Reset vị trí đã chọn sau khi add thành công
                    _selectedSparePartLocation = null;
                    _selectedSparePartSlot = 0;
                }
            }
        }

        private void button154_Click(object? sender, EventArgs e)
        {
            if (_currentSelectedPart == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new AddSpartPartForm(isEditMode: true))
            {
                form.FillData(_currentSelectedPart.Name, _currentSelectedPart.Quantity,
                    _currentSelectedPart.Location, _currentSelectedPart.Slot,
                    _currentSelectedPart.ImagePath);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (form.Location != _currentSelectedPart.Location || form.Slot != _currentSelectedPart.Slot)
                    {
                        var existingPart = _sparePartManager.GetByLocation(form.Location, form.Slot);
                        if (existingPart != null && existingPart.Id != _currentSelectedPart.Id)
                        {
                            MessageBox.Show($"Vị trí {form.Location}:{form.Slot} đã có sản phẩm '{existingPart.Name}'!\nKhông thể chuyển sản phẩm sang vị trí này.",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    _currentSelectedPart.Name = form.ProductName;
                    _currentSelectedPart.Quantity = form.Quantity;
                    _currentSelectedPart.Location = form.Location;
                    _currentSelectedPart.Slot = form.Slot;
                    _currentSelectedPart.ImagePath = form.ImagePath;

                    _sparePartManager.Update(_currentSelectedPart);
                    LoadSparePartData();
                    HighlightLocation(_currentSelectedPart.Location, _currentSelectedPart.Slot);
                    DisplayPartInfo(_currentSelectedPart);
                    MessageBox.Show("Sửa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void HighlightLocation(string location, int slot)
        {
            RefreshButtonDisplay();
            string locationKey = $"{location}:{slot}";
            if (_locationButtons.TryGetValue(locationKey, out var btn))
            {
                btn.BackColor = Color.Yellow;
                btn.ForeColor = Color.Orange;
                btn.FlatAppearance.BorderColor = Color.Orange;
                btn.FlatAppearance.BorderSize = 3;
            }
        }

        private void button152_Click(object? sender, EventArgs e)
        {
            var searchName = textBox5?.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchName))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm để tìm kiếm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var matchedParts = _sparePartManager.GetAll()
                .Where(p => p.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matchedParts.Count > 0)
            {
                if (matchedParts.Count == 1)
                {
                    var part = matchedParts.First();
                    LoadSparePartData();
                    HighlightLocation(part.Location, part.Slot);
                    DisplayPartInfo(part);
                    MessageBox.Show($"Tìm thấy sản phẩm: {part.Name}\nVị trí: {part.Location}:{part.Slot}", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ShowSearchSuggestions(matchedParts);
                }
            }
            else
            {
                MessageBox.Show($"Không tìm thấy sản phẩm nào chứa '{searchName}'!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSparePartData();
                ClearPartInfo();
            }
        }

        private void ShowSearchSuggestions(List<SparePart> matchedParts)
        {
            // Tạo form gợi ý
            var suggestionForm = new Form
            {
                Text = "Chọn sản phẩm",
                Size = new Size(500, 400),
                StartPosition = FormStartPosition.CenterParent
            };

            var label = new Label
            {
                Text = $"Tìm thấy {matchedParts.Count} sản phẩm. Vui lòng chọn:",
                Location = new Point(10, 10),
                AutoSize = true
            };

            var listBox = new ListBox
            {
                Location = new Point(10, 40),
                Size = new Size(460, 280),
                DisplayMember = "DisplayText"
            };

            foreach (var part in matchedParts)
            {
                listBox.Items.Add(new
                {
                    Part = part,
                    DisplayText = $"{part.Name} - {part.Location}:{part.Slot} (SL: {part.Quantity})"
                });
            }

            var btnSelect = new Button
            {
                Text = "Chọn",
                Location = new Point(300, 330),
                Size = new Size(80, 30)
            };

            var btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(390, 330),
                Size = new Size(80, 30)
            };

            btnSelect.Click += (s, e) =>
            {
                if (listBox.SelectedItem != null)
                {
                    dynamic selected = listBox.SelectedItem;
                    var selectedPart = (SparePart)selected.Part;

                    LoadSparePartData();
                    HighlightLocation(selectedPart.Location, selectedPart.Slot);
                    DisplayPartInfo(selectedPart);

                    suggestionForm.Close();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnCancel.Click += (s, e) =>
            {
                suggestionForm.Close();
            };

            suggestionForm.Controls.Add(label);
            suggestionForm.Controls.Add(listBox);
            suggestionForm.Controls.Add(btnSelect);
            suggestionForm.Controls.Add(btnCancel);

            suggestionForm.ShowDialog(this);
        }

        private void button155_Click(object? sender, EventArgs e)
        {
            if (_currentSelectedPart == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn chắc chắn muốn xóa sản phẩm '{_currentSelectedPart.Name}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _sparePartManager.Delete(_currentSelectedPart.Id);
                LoadSparePartData();
                ClearPartInfo();
                MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnManage_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        //private void groupBox2_Enter(object sender, EventArgs e)
        

        // ========== JIG Management Methods ==========

        private void JigLevelButton_Click(Button levelBtn)
        {
            var tag = levelBtn?.Tag?.ToString();
            if (string.IsNullOrEmpty(tag)) return;

            // Parse tag: "A:1:3" (Rack:SubRack:Level)
            var parts = tag.Split(':');
            if (parts.Length != 3 || !int.TryParse(parts[1], out int subRack) || !int.TryParse(parts[2], out int level))
                return;

            string rack = parts[0];

            // Lưu vị trí đã chọn
            _selectedJigRack = rack;
            _selectedJigSubRack = subRack;
            _selectedJigLevel = level;

            // Load data and highlight this location
            LoadJigData();
            HighlightJigLocation(rack, subRack, level);

            // Get JIG at this location
            var jig = _jigManager.GetByLocation(rack, subRack, level);
            if (jig != null)
            {
                DisplayJigInfo(jig);
            }
        }

        private void HighlightJigLocation(string rack, int subRack, int level)
        {
            RefreshJigButtonDisplay();
            
            // Highlight the specific level button for this location
            string locationKey = $"{rack}:{subRack}";
            if (_jigLevelButtons.TryGetValue(locationKey, out var levelButtons))
            {
                if (level >= 1 && level <= 4)
                {
                    var btn = levelButtons[level - 1];
                    btn.BackColor = Color.Yellow;
                    btn.ForeColor = Color.Orange;
                    btn.Font = new Font(btn.Font, FontStyle.Bold);
                }
            }
        }

        private void DisplayJigInfo(Jig jig)
        {
            _currentSelectedJig = jig;
            textBox8.Text = jig.Name;
            textBox7.Text = jig.Quantity.ToString();
            textBox6.Text = $"{jig.Level}-{jig.Rack}{jig.SubRack}";  // Format: "Level-RackSubRack" (e.g., "3-A1")

            if (!string.IsNullOrEmpty(jig.ImagePath) && File.Exists(jig.ImagePath))
            {
                try
                {
                    pictureBox2.Image = Image.FromFile(jig.ImagePath);
                }
                catch
                {
                    pictureBox2.Image = null;
                }
            }
            else
            {
                pictureBox2.Image = null;
            }
        }

        private void ClearJigInfo()
        {
            _currentSelectedJig = null;
            textBox8.Clear();
            textBox7.Clear();
            textBox6.Clear();
            pictureBox2.Image = null;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var form = new AddJigForm())
            {
                // Nếu có vị trí đã chọn, tự động chọn nó trong form
                if (_selectedJigRack != null)
                {
                    form.SetSelection(_selectedJigRack, _selectedJigSubRack, _selectedJigLevel);
                }

                if (form.ShowDialog() == DialogResult.OK)
                {
                    var existingJig = _jigManager.GetByLocation(form.Rack, form.SubRack, form.Level);
                    if (existingJig != null)
                    {
                        MessageBox.Show($"Vị trí {form.Level}-{form.Rack}{form.SubRack} đã có JIG '{existingJig.Name}'!\nChỉ có thể sửa hoặc xóa JIG này.", 
                            "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newJig = new Jig
                    {
                        Name = form.JigName,
                        Quantity = form.Quantity,
                        Rack = form.Rack,
                        SubRack = form.SubRack,
                        Level = form.Level,
                        ImagePath = form.ImagePath
                    };

                    _jigManager.Add(newJig);
                    LoadJigData();
                    HighlightJigLocation(newJig.Rack, newJig.SubRack, newJig.Level);
                    DisplayJigInfo(newJig);
                    MessageBox.Show("Thêm JIG thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Reset vị trí đã chọn sau khi add thành công
                    _selectedJigRack = null;
                    _selectedJigSubRack = 0;
                    _selectedJigLevel = 0;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_currentSelectedJig == null)
            {
                MessageBox.Show("Vui lòng chọn JIG để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new AddJigForm(isEditMode: true))
            {
                form.FillData(_currentSelectedJig.Name, _currentSelectedJig.Quantity, 
                    _currentSelectedJig.Rack, _currentSelectedJig.SubRack, _currentSelectedJig.Level, 
                    _currentSelectedJig.ImagePath);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (form.Rack != _currentSelectedJig.Rack || form.SubRack != _currentSelectedJig.SubRack || form.Level != _currentSelectedJig.Level)
                    {
                        var existingJig = _jigManager.GetByLocation(form.Rack, form.SubRack, form.Level);
                        if (existingJig != null && existingJig.Id != _currentSelectedJig.Id)
                        {
                            MessageBox.Show($"Vị trí {form.Level}-{form.Rack}{form.SubRack} đã có JIG '{existingJig.Name}'!\nKhông thể chuyển JIG sang vị trí này.", 
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    _currentSelectedJig.Name = form.JigName;
                    _currentSelectedJig.Quantity = form.Quantity;
                    _currentSelectedJig.Rack = form.Rack;
                    _currentSelectedJig.SubRack = form.SubRack;
                    _currentSelectedJig.Level = form.Level;
                    _currentSelectedJig.ImagePath = form.ImagePath;

                    _jigManager.Update(_currentSelectedJig);
                    LoadJigData();
                    HighlightJigLocation(_currentSelectedJig.Rack, _currentSelectedJig.SubRack, _currentSelectedJig.Level);
                    DisplayJigInfo(_currentSelectedJig);
                    MessageBox.Show("Sửa JIG thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_currentSelectedJig == null)
            {
                MessageBox.Show("Vui lòng chọn JIG để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn chắc chắn muốn xóa JIG '{_currentSelectedJig.Name}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _jigManager.Delete(_currentSelectedJig.Id);
                LoadJigData();
                ClearJigInfo();
                MessageBox.Show("Xóa JIG thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var searchName = textBox1?.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchName))
            {
                MessageBox.Show("Vui lòng nhập tên JIG để tìm kiếm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var matchedJigs = _jigManager.GetAll()
                .Where(j => j.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matchedJigs.Count > 0)
            {
                if (matchedJigs.Count == 1)
                {
                    var jig = matchedJigs.First();
                    LoadJigData();
                    HighlightJigLocation(jig.Rack, jig.SubRack, jig.Level);
                    DisplayJigInfo(jig);
                    MessageBox.Show($"Tìm thấy JIG: {jig.Name}\nVị trí: {jig.Level}-{jig.Rack}{jig.SubRack}", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ShowJigSearchSuggestions(matchedJigs);
                }
            }
            else
            {
                MessageBox.Show($"Không tìm thấy JIG nào chứa '{searchName}'!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadJigData();
                ClearJigInfo();
            }
        }

        private void ShowJigSearchSuggestions(List<Jig> matchedJigs)
        {
            var suggestionForm = new Form
            {
                Text = "Chọn JIG",
                Size = new Size(500, 400),
                StartPosition = FormStartPosition.CenterParent
            };

            var label = new Label
            {
                Text = $"Tìm thấy {matchedJigs.Count} JIG. Vui lòng chọn:",
                Location = new Point(10, 10),
                AutoSize = true
            };

            var listBox = new ListBox
            {
                Location = new Point(10, 40),
                Size = new Size(460, 280),
                DisplayMember = "DisplayText"
            };

            foreach (var jig in matchedJigs)
            {
                listBox.Items.Add(new
                {
                    Jig = jig,
                    DisplayText = $"{jig.Name} - {jig.Level}-{jig.Rack}{jig.SubRack} (SL: {jig.Quantity})"
                });
            }

            var btnSelect = new Button
            {
                Text = "Chọn",
                Location = new Point(300, 330),
                Size = new Size(80, 30)
            };

            var btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(390, 330),
                Size = new Size(80, 30)
            };

            btnSelect.Click += (s, e) =>
            {
                if (listBox.SelectedItem != null)
                {
                    dynamic selected = listBox.SelectedItem;
                    var selectedJig = (Jig)selected.Jig;

                    LoadJigData();
                    HighlightJigLocation(selectedJig.Rack, selectedJig.SubRack, selectedJig.Level);
                    DisplayJigInfo(selectedJig);

                    suggestionForm.Close();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một JIG!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnCancel.Click += (s, e) =>
            {
                suggestionForm.Close();
            };

            suggestionForm.Controls.Add(label);
            suggestionForm.Controls.Add(listBox);
            suggestionForm.Controls.Add(btnSelect);
            suggestionForm.Controls.Add(btnCancel);

            suggestionForm.ShowDialog(this);
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
