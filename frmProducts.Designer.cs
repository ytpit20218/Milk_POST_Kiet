namespace MilkTeaPOS
{
    partial class frmProducts
    {
        private System.ComponentModel.IContainer components = null;

        // Panels
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlForm;

        // Header
        private System.Windows.Forms.Label lblTitle;

        // Toolbar buttons
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;

        // Search
        private System.Windows.Forms.Label lblSearchLabel;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cboFilterCategory;

        // DataGridView
        private System.Windows.Forms.DataGridView dgvProducts;

        // Form fields
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblBasePrice;
        private System.Windows.Forms.NumericUpDown numBasePrice;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblImageUrl;
        private System.Windows.Forms.TextBox txtImageUrl;
        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.Label lblIsAvailable;
        private System.Windows.Forms.CheckBox chkIsAvailable;
        private System.Windows.Forms.Label lblIsFeatured;
        private System.Windows.Forms.CheckBox chkIsFeatured;
        private System.Windows.Forms.Label lblPreparationTime;
        private System.Windows.Forms.NumericUpDown numPreparationTime;
        private System.Windows.Forms.PictureBox picPreview;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlToolbar = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            pnlSearch = new Panel();
            lblSearchLabel = new Label();
            txtSearch = new TextBox();
            lblFilterCategory = new Label();
            cboFilterCategory = new ComboBox();
            pnlMain = new Panel();
            dgvProducts = new DataGridView();
            pnlForm = new Panel();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblBasePrice = new Label();
            numBasePrice = new NumericUpDown();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblImageUrl = new Label();
            txtImageUrl = new TextBox();
            btnBrowseImage = new Button();
            lblIsAvailable = new Label();
            chkIsAvailable = new CheckBox();
            lblIsFeatured = new Label();
            chkIsFeatured = new CheckBox();
            lblPreparationTime = new Label();
            numPreparationTime = new NumericUpDown();
            picPreview = new PictureBox();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBasePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPreparationTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1198, 80);
            pnlHeader.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 55, 72);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(450, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\U0001f964 Quản lý sản phẩm";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 80);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1198, 60);
            pnlToolbar.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(72, 187, 120);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "➕ Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(255, 193, 7);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(140, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "✏️ Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(260, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 40);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "🗑️ Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(380, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 40);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "🔄 Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.White;
            pnlSearch.Controls.Add(lblSearchLabel);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblFilterCategory);
            pnlSearch.Controls.Add(cboFilterCategory);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 140);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1198, 60);
            pnlSearch.TabIndex = 1;
            // 
            // lblSearchLabel
            // 
            lblSearchLabel.Cursor = Cursors.Hand;
            lblSearchLabel.Font = new Font("Segoe UI", 12F);
            lblSearchLabel.ForeColor = Color.FromArgb(45, 55, 72);
            lblSearchLabel.Location = new Point(20, 15);
            lblSearchLabel.Name = "lblSearchLabel";
            lblSearchLabel.Size = new Size(100, 30);
            lblSearchLabel.TabIndex = 0;
            lblSearchLabel.Text = "🔍 Tìm kiếm:";
            lblSearchLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(247, 249, 252);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 12F);
            txtSearch.Location = new Point(130, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập tên sản phẩm...";
            txtSearch.Size = new Size(280, 29);
            txtSearch.TabIndex = 1;
            txtSearch.KeyPress += txtSearch_KeyPress;
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.Font = new Font("Segoe UI", 12F);
            lblFilterCategory.ForeColor = Color.FromArgb(45, 55, 72);
            lblFilterCategory.Location = new Point(430, 15);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(100, 30);
            lblFilterCategory.TabIndex = 2;
            lblFilterCategory.Text = "Danh mục:";
            lblFilterCategory.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboFilterCategory
            // 
            cboFilterCategory.BackColor = Color.FromArgb(247, 249, 252);
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.FlatStyle = FlatStyle.Flat;
            cboFilterCategory.Font = new Font("Segoe UI", 12F);
            cboFilterCategory.Location = new Point(540, 15);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(220, 29);
            cboFilterCategory.TabIndex = 3;
            cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(247, 249, 252);
            pnlMain.Controls.Add(dgvProducts);
            pnlMain.Controls.Add(pnlForm);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 200);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(20);
            pnlMain.Size = new Size(1198, 698);
            pnlMain.TabIndex = 0;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.Location = new Point(20, 20);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowTemplate.Height = 50;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1140, 350);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(lblName);
            pnlForm.Controls.Add(txtName);
            pnlForm.Controls.Add(lblCategory);
            pnlForm.Controls.Add(cboCategory);
            pnlForm.Controls.Add(lblBasePrice);
            pnlForm.Controls.Add(numBasePrice);
            pnlForm.Controls.Add(lblDescription);
            pnlForm.Controls.Add(txtDescription);
            pnlForm.Controls.Add(lblImageUrl);
            pnlForm.Controls.Add(txtImageUrl);
            pnlForm.Controls.Add(btnBrowseImage);
            pnlForm.Controls.Add(lblIsAvailable);
            pnlForm.Controls.Add(chkIsAvailable);
            pnlForm.Controls.Add(lblIsFeatured);
            pnlForm.Controls.Add(chkIsFeatured);
            pnlForm.Controls.Add(lblPreparationTime);
            pnlForm.Controls.Add(numPreparationTime);
            pnlForm.Controls.Add(picPreview);
            pnlForm.Location = new Point(20, 390);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(30);
            pnlForm.Size = new Size(1140, 290);
            pnlForm.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 11F);
            lblName.ForeColor = Color.FromArgb(45, 55, 72);
            lblName.Location = new Point(30, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(130, 30);
            lblName.TabIndex = 0;
            lblName.Text = "Tên sản phẩm:";
            lblName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 11F);
            txtName.Location = new Point(170, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 1;
            // 
            // lblCategory
            // 
            lblCategory.Font = new Font("Segoe UI", 11F);
            lblCategory.ForeColor = Color.FromArgb(45, 55, 72);
            lblCategory.Location = new Point(30, 75);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(130, 30);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Danh mục:";
            lblCategory.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FlatStyle = FlatStyle.Flat;
            cboCategory.Font = new Font("Segoe UI", 11F);
            cboCategory.Location = new Point(170, 75);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(250, 28);
            cboCategory.TabIndex = 3;
            // 
            // lblBasePrice
            // 
            lblBasePrice.Font = new Font("Segoe UI", 11F);
            lblBasePrice.ForeColor = Color.FromArgb(45, 55, 72);
            lblBasePrice.Location = new Point(30, 120);
            lblBasePrice.Name = "lblBasePrice";
            lblBasePrice.Size = new Size(130, 30);
            lblBasePrice.TabIndex = 4;
            lblBasePrice.Text = "Giá (VNĐ):";
            lblBasePrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numBasePrice
            // 
            numBasePrice.DecimalPlaces = 0;
            numBasePrice.Font = new Font("Segoe UI", 11F);
            numBasePrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numBasePrice.Location = new Point(170, 120);
            numBasePrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numBasePrice.Name = "numBasePrice";
            numBasePrice.Size = new Size(250, 27);
            numBasePrice.TabIndex = 5;
            numBasePrice.ThousandsSeparator = true;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 11F);
            lblDescription.ForeColor = Color.FromArgb(45, 55, 72);
            lblDescription.Location = new Point(30, 165);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(130, 30);
            lblDescription.TabIndex = 6;
            lblDescription.Text = "Mô tả:";
            lblDescription.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 11F);
            txtDescription.Location = new Point(170, 165);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(250, 60);
            txtDescription.TabIndex = 7;
            // 
            // lblImageUrl
            // 
            lblImageUrl.Font = new Font("Segoe UI", 11F);
            lblImageUrl.ForeColor = Color.FromArgb(45, 55, 72);
            lblImageUrl.Location = new Point(30, 240);
            lblImageUrl.Name = "lblImageUrl";
            lblImageUrl.Size = new Size(130, 30);
            lblImageUrl.TabIndex = 8;
            lblImageUrl.Text = "Hình ảnh:";
            lblImageUrl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtImageUrl
            // 
            txtImageUrl.BorderStyle = BorderStyle.FixedSingle;
            txtImageUrl.Font = new Font("Segoe UI", 11F);
            txtImageUrl.Location = new Point(170, 240);
            txtImageUrl.Name = "txtImageUrl";
            txtImageUrl.Size = new Size(170, 27);
            txtImageUrl.TabIndex = 9;
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.BackColor = Color.FromArgb(108, 117, 125);
            btnBrowseImage.Cursor = Cursors.Hand;
            btnBrowseImage.FlatAppearance.BorderSize = 0;
            btnBrowseImage.FlatStyle = FlatStyle.Flat;
            btnBrowseImage.Font = new Font("Segoe UI", 10F);
            btnBrowseImage.ForeColor = Color.White;
            btnBrowseImage.Location = new Point(350, 240);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(70, 30);
            btnBrowseImage.TabIndex = 10;
            btnBrowseImage.Text = "📁 Duyệt";
            btnBrowseImage.UseVisualStyleBackColor = false;
            btnBrowseImage.Click += btnBrowseImage_Click;
            // 
            // lblIsAvailable
            // 
            lblIsAvailable.Font = new Font("Segoe UI", 11F);
            lblIsAvailable.ForeColor = Color.FromArgb(45, 55, 72);
            lblIsAvailable.Location = new Point(460, 30);
            lblIsAvailable.Name = "lblIsAvailable";
            lblIsAvailable.Size = new Size(130, 30);
            lblIsAvailable.TabIndex = 11;
            lblIsAvailable.Text = "Có bán:";
            lblIsAvailable.TextAlign = ContentAlignment.MiddleRight;
            // 
            // chkIsAvailable
            // 
            chkIsAvailable.Checked = true;
            chkIsAvailable.CheckState = CheckState.Checked;
            chkIsAvailable.Font = new Font("Segoe UI", 11F);
            chkIsAvailable.ForeColor = Color.FromArgb(45, 55, 72);
            chkIsAvailable.Location = new Point(600, 35);
            chkIsAvailable.Name = "chkIsAvailable";
            chkIsAvailable.Size = new Size(150, 25);
            chkIsAvailable.TabIndex = 12;
            chkIsAvailable.Text = "Đang bán";
            // 
            // lblIsFeatured
            // 
            lblIsFeatured.Font = new Font("Segoe UI", 11F);
            lblIsFeatured.ForeColor = Color.FromArgb(45, 55, 72);
            lblIsFeatured.Location = new Point(460, 75);
            lblIsFeatured.Name = "lblIsFeatured";
            lblIsFeatured.Size = new Size(130, 30);
            lblIsFeatured.TabIndex = 13;
            lblIsFeatured.Text = "Nổi bật:";
            lblIsFeatured.TextAlign = ContentAlignment.MiddleRight;
            // 
            // chkIsFeatured
            // 
            chkIsFeatured.Font = new Font("Segoe UI", 11F);
            chkIsFeatured.ForeColor = Color.FromArgb(45, 55, 72);
            chkIsFeatured.Location = new Point(600, 80);
            chkIsFeatured.Name = "chkIsFeatured";
            chkIsFeatured.Size = new Size(150, 25);
            chkIsFeatured.TabIndex = 14;
            chkIsFeatured.Text = "Sản phẩm nổi bật";
            // 
            // lblPreparationTime
            // 
            lblPreparationTime.Font = new Font("Segoe UI", 11F);
            lblPreparationTime.ForeColor = Color.FromArgb(45, 55, 72);
            lblPreparationTime.Location = new Point(460, 120);
            lblPreparationTime.Name = "lblPreparationTime";
            lblPreparationTime.Size = new Size(130, 30);
            lblPreparationTime.TabIndex = 15;
            lblPreparationTime.Text = "TG chuẩn bị (phút):";
            lblPreparationTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numPreparationTime
            // 
            numPreparationTime.Font = new Font("Segoe UI", 11F);
            numPreparationTime.Location = new Point(600, 120);
            numPreparationTime.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numPreparationTime.Name = "numPreparationTime";
            numPreparationTime.Size = new Size(150, 27);
            numPreparationTime.TabIndex = 16;
            numPreparationTime.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // picPreview
            // 
            picPreview.BackColor = Color.FromArgb(247, 249, 252);
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(460, 165);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(200, 100);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 17;
            picPreview.TabStop = false;
            // 
            // frmProducts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 252);
            ClientSize = new Size(1198, 898);
            Controls.Add(pnlMain);
            Controls.Add(pnlSearch);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Name = "frmProducts";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\U0001f964 Quản lý sản phẩm - MilkTea POS";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBasePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPreparationTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
        }
    }
}
