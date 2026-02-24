namespace Manager_EQM.Forms
{
    public partial class AddJigForm : Form
    {
        private System.ComponentModel.IContainer? components = null;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string JigName { get; set; } = string.Empty;
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Quantity { get; set; }
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Rack { get; set; } = string.Empty;
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int SubRack { get; set; }
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Level { get; set; }
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string ImagePath { get; set; } = string.Empty;

        private bool _isEditMode = false;
        private ComboBox? _cmbLocation;
        private ComboBox? _cmbLevel;
        private TextBox? _txtName;
        private TextBox? _txtQty;
        private Label? _lblImagePath;

        public AddJigForm(bool isEditMode = false)
        {
            _isEditMode = isEditMode;
            InitializeComponent();
            this.Text = _isEditMode ? "Sửa JIG" : "Thêm JIG";
        }

        public void SetSelection(string rack, int subRack, int level)
        {
            if (_cmbLocation != null)
            {
                string location = $"{rack}{subRack}";
                _cmbLocation.SelectedItem = location;
            }
            if (_cmbLevel != null)
            {
                _cmbLevel.SelectedItem = level;
            }
        }

        public void FillData(string name, int quantity, string rack, int subRack, int level, string imagePath)
        {
            if (_txtName != null)
                _txtName.Text = name;
            if (_txtQty != null)
                _txtQty.Text = quantity.ToString();
            if (_cmbLocation != null)
            {
                string location = $"{rack}{subRack}";
                _cmbLocation.SelectedItem = location;
            }
            if (_cmbLevel != null)
                _cmbLevel.SelectedItem = level;
            
            ImagePath = imagePath;
            if (_lblImagePath != null && !string.IsNullOrEmpty(imagePath))
                _lblImagePath.Text = Path.GetFileName(imagePath);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // Form
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(550, 480);
            Name = "AddJigForm";
            Text = "Thêm JIG";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(250, 250, 250);
            StartPosition = FormStartPosition.CenterParent;

            // Tên JIG
            var lblName = new Label 
            { 
                Text = "📝 Tên JIG:", 
                Location = new Point(20, 20), 
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };
            _txtName = new TextBox 
            { 
                Location = new Point(180, 20), 
                Size = new Size(320, 30), 
                Name = "txtName",
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Số lượng
            var lblQty = new Label 
            { 
                Text = "📊 Số lượng:", 
                Location = new Point(20, 70), 
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };
            _txtQty = new TextBox 
            { 
                Location = new Point(180, 70), 
                Size = new Size(320, 30),
                Name = "txtQty",
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Location (Rack:SubRack combined)
            var lblLocation = new Label 
            { 
                Text = "📍 Vị trí (Rack:SubRack):", 
                Location = new Point(20, 120), 
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };
            _cmbLocation = new ComboBox 
            { 
                Location = new Point(180, 120), 
                Size = new Size(320, 30),
                Name = "cmbLocation",
                Font = new Font("Segoe UI", 9F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            // Populate combined locations: A1, A2, A3, A4, B1, B2, B3, B4, etc.
            var racks = new[] { "A", "B", "C", "D" };
            var subRacks = new[] { 1, 2, 3, 4 };
            foreach (var rack in racks)
            {
                foreach (var subRack in subRacks)
                {
                    _cmbLocation.Items.Add($"{rack}{subRack}");
                }
            }

            // Level (Tầng)
            var lblLevel = new Label 
            { 
                Text = "📍 Tầng:", 
                Location = new Point(20, 170), 
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };
            _cmbLevel = new ComboBox 
            { 
                Location = new Point(180, 170), 
                Size = new Size(320, 30),
                Name = "cmbLevel",
                Font = new Font("Segoe UI", 9F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbLevel.Items.AddRange(new object[] { 1, 2, 3, 4 });

            // Nút chọn hình ảnh
            var btnBrowse = new Button 
            { 
                Text = "📁 Chọn hình ảnh", 
                Location = new Point(180, 220), 
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBrowse.Click += BtnBrowse_Click;

            // Đường dẫn hình ảnh
            _lblImagePath = new Label 
            { 
                Text = "", 
                Location = new Point(20, 260), 
                Size = new Size(480, 20),
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            // Nút OK
            var btnOK = new Button 
            { 
                Text = "✅ OK", 
                Location = new Point(180, 300), 
                Size = new Size(140, 40),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };

            // Nút Cancel
            var btnCancel = new Button 
            { 
                Text = "❌ Hủy", 
                Location = new Point(360, 300), 
                Size = new Size(140, 40),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            btnOK.Click += (s, e) =>
            {
                if (ValidateForm())
                {
                    JigName = _txtName?.Text ?? string.Empty;
                    if (int.TryParse(_txtQty?.Text, out int qty))
                        Quantity = qty;
                    
                    // Parse location (e.g., "A1" -> Rack="A", SubRack=1)
                    string location = _cmbLocation?.SelectedItem?.ToString() ?? string.Empty;
                    if (!string.IsNullOrEmpty(location) && location.Length >= 2)
                    {
                        Rack = location[0].ToString(); // First character is rack (A, B, C, D)
                        if (int.TryParse(location.Substring(1), out int subRack))
                            SubRack = subRack;
                    }
                    
                    if (_cmbLevel?.SelectedItem != null && int.TryParse(_cmbLevel.SelectedItem.ToString(), out int level))
                        Level = level;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };

            this.Controls.Add(lblName);
            this.Controls.Add(_txtName);
            this.Controls.Add(lblQty);
            this.Controls.Add(_txtQty);
            this.Controls.Add(lblLocation);
            this.Controls.Add(_cmbLocation);
            this.Controls.Add(lblLevel);
            this.Controls.Add(_cmbLevel);
            this.Controls.Add(btnBrowse);
            this.Controls.Add(_lblImagePath);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);
        }

        private void BtnBrowse_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ImagePath = ofd.FileName;
                    if (_lblImagePath != null)
                        _lblImagePath.Text = ofd.FileName;
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(_txtName?.Text))
            {
                MessageBox.Show("Vui lòng nhập tên JIG!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(_txtQty?.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (_cmbLocation?.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Vị trí (Rack:SubRack)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (_cmbLevel?.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Tầng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
