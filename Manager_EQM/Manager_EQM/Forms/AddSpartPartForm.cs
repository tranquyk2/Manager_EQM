namespace Manager_EQM.Forms
{
    public partial class AddSpartPartForm : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string ProductName { get; set; } = string.Empty;
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Quantity { get; set; }
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Location { get; set; } = string.Empty;
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Slot { get; set; }
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string ImagePath { get; set; } = string.Empty;

        private bool _isEditMode = false;
        private ComboBox? _cmbLocation;
        private ComboBox? _cmbSlot;
        private TextBox? _txtName;
        private TextBox? _txtQty;
        private Label? _lblImagePath;

        public AddSpartPartForm(bool isEditMode = false)
        {
            _isEditMode = isEditMode;
            InitializeComponent();
            this.Text = _isEditMode ? "Sửa Sản Phẩm" : "Thêm Sản Phẩm";
        }

        public void SetSelection(string location, int slot)
        {
            if (_cmbLocation != null)
            {
                _cmbLocation.SelectedItem = location;
            }
            if (_cmbSlot != null)
            {
                _cmbSlot.SelectedItem = slot;
            }
        }

        public void FillData(string name, int quantity, string location, int slot, string imagePath)
        {
            if (_txtName != null)
                _txtName.Text = name;
            if (_txtQty != null)
                _txtQty.Text = quantity.ToString();
            if (_cmbLocation != null)
                _cmbLocation.SelectedItem = location;
            if (_cmbSlot != null)
                _cmbSlot.SelectedItem = slot;
            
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
            Name = "AddSpartPartForm";
            Text = "Thêm Sản Phẩm";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(250, 250, 250);
            StartPosition = FormStartPosition.CenterParent;

            // Tên sản phẩm
            var lblName = new Label 
            { 
                Text = "📝 Tên sản phẩm:", 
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

            // Vị trí (Rack)
            var lblLocation = new Label 
            { 
                Text = "📍 Vị trí (Rack):", 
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
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            _cmbLocation.Items.AddRange(new[] { "A1", "A2", "B1", "B2", "C1", "C2" });

            // Slot
            var lblSlot = new Label 
            { 
                Text = "🔢 Slot:", 
                Location = new Point(20, 170), 
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };
            _cmbSlot = new ComboBox 
            { 
                Location = new Point(180, 170), 
                Size = new Size(320, 30), 
                Name = "cmbSlot",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            // Thêm các slot từ 1-25
            for (int i = 1; i <= 25; i++)
            {
                _cmbSlot.Items.Add(i);
            }

            // Hình ảnh
            var lblImage = new Label 
            { 
                Text = "🖼️ Hình ảnh:", 
                Location = new Point(20, 220), 
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };
            var btnChooseImage = new Button 
            { 
                Text = "📂 Chọn hình", 
                Location = new Point(180, 220), 
                Size = new Size(110, 35),
                Name = "btnChooseImage",
                BackColor = Color.FromArgb(156, 39, 176),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnChooseImage.FlatAppearance.BorderColor = Color.FromArgb(156, 39, 176);
            
            _lblImagePath = new Label 
            { 
                Location = new Point(300, 220), 
                Size = new Size(200, 35), 
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 8F),
                BackColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            // Buttons
            var btnOK = new Button 
            { 
                Text = _isEditMode ? "✅ Sửa" : "➕ Thêm", 
                Location = new Point(180, 280), 
                Size = new Size(140, 45),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnOK.FlatAppearance.BorderColor = Color.FromArgb(76, 175, 80);
            
            var btnCancel = new Button 
            { 
                Text = "❌ Hủy", 
                Location = new Point(340, 280), 
                Size = new Size(140, 45),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(244, 67, 54);

            // Events
            btnChooseImage.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog { Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        ImagePath = ofd.FileName;
                        _lblImagePath.Text = Path.GetFileName(ImagePath);
                    }
                }
            };

            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtName.Text) || string.IsNullOrWhiteSpace(_txtQty.Text) || 
                    _cmbLocation.SelectedIndex == -1 || _cmbSlot.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "⚠️ Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(_txtQty.Text, out int qty))
                {
                    MessageBox.Show("Số lượng phải là số!", "❌ Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ProductName = _txtName.Text;
                Quantity = qty;
                Location = _cmbLocation.SelectedItem.ToString() ?? "";
                Slot = (int)_cmbSlot.SelectedItem;

                DialogResult = DialogResult.OK;
                Close();
            };

            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            // Add controls
            Controls.Add(lblName);
            Controls.Add(_txtName);
            Controls.Add(lblQty);
            Controls.Add(_txtQty);
            Controls.Add(lblLocation);
            Controls.Add(_cmbLocation);
            Controls.Add(lblSlot);
            Controls.Add(_cmbSlot);
            Controls.Add(lblImage);
            Controls.Add(btnChooseImage);
            Controls.Add(_lblImagePath);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);

            StartPosition = FormStartPosition.CenterParent;
        }

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
