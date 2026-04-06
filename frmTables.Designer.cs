namespace MilkTeaPOS
{
    partial class frmTables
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
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.TextBox txtLocationFilter;
        private System.Windows.Forms.Button btnSearch;

        // DataGridView
        private System.Windows.Forms.DataGridView dgvTables;

        // Form fields
        private System.Windows.Forms.Label lblTableName;
        private System.Windows.Forms.TextBox txtTableName;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.NumericUpDown numCapacity;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;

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
            cboStatusFilter = new ComboBox();
            txtLocationFilter = new TextBox();
            btnSearch = new Button();
            pnlMain = new Panel();
            dgvTables = new DataGridView();
            pnlForm = new Panel();
            lblTableName = new Label();
            txtTableName = new TextBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblCapacity = new Label();
            numCapacity = new NumericUpDown();
            lblLocation = new Label();
            txtLocation = new TextBox();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTables).BeginInit();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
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
            lblTitle.Text = "\U0001fa91 Quản lý Bàn";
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
            btnDelete.Text = "\U0001f5d1️ Xóa";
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
            btnRefresh.Text = "\U0001f504 Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.White;
            pnlSearch.Controls.Add(lblSearchLabel);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(cboStatusFilter);
            pnlSearch.Controls.Add(txtLocationFilter);
            pnlSearch.Controls.Add(btnSearch);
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
            lblSearchLabel.Text = "\U0001f50d Tìm kiếm:";
            lblSearchLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(247, 249, 252);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 12F);
            txtSearch.Location = new Point(130, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tên bàn...";
            txtSearch.Size = new Size(180, 29);
            txtSearch.TabIndex = 1;
            txtSearch.KeyPress += txtSearch_KeyPress;
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.BackColor = Color.FromArgb(247, 249, 252);
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.FlatStyle = FlatStyle.Flat;
            cboStatusFilter.Font = new Font("Segoe UI", 11F);
            cboStatusFilter.Location = new Point(320, 15);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(170, 28);
            cboStatusFilter.TabIndex = 2;
            // 
            // txtLocationFilter
            // 
            txtLocationFilter.BackColor = Color.FromArgb(247, 249, 252);
            txtLocationFilter.BorderStyle = BorderStyle.FixedSingle;
            txtLocationFilter.Font = new Font("Segoe UI", 12F);
            txtLocationFilter.Location = new Point(500, 15);
            txtLocationFilter.Name = "txtLocationFilter";
            txtLocationFilter.PlaceholderText = "Khu vực...";
            txtLocationFilter.Size = new Size(150, 29);
            txtLocationFilter.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(45, 55, 72);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(660, 14);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 31);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(247, 249, 252);
            pnlMain.Controls.Add(dgvTables);
            pnlMain.Controls.Add(pnlForm);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 200);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(20);
            pnlMain.Size = new Size(1198, 698);
            pnlMain.TabIndex = 0;
            // 
            // dgvTables
            // 
            dgvTables.AllowUserToAddRows = false;
            dgvTables.AllowUserToDeleteRows = false;
            dgvTables.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTables.BackgroundColor = Color.White;
            dgvTables.BorderStyle = BorderStyle.None;
            dgvTables.Location = new Point(20, 20);
            dgvTables.MultiSelect = false;
            dgvTables.Name = "dgvTables";
            dgvTables.RowHeadersVisible = false;
            dgvTables.RowTemplate.Height = 50;
            dgvTables.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTables.Size = new Size(1140, 420);
            dgvTables.TabIndex = 0;
            dgvTables.CellClick += dgvTables_CellClick;
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(lblTableName);
            pnlForm.Controls.Add(txtTableName);
            pnlForm.Controls.Add(lblStatus);
            pnlForm.Controls.Add(cboStatus);
            pnlForm.Controls.Add(lblCapacity);
            pnlForm.Controls.Add(numCapacity);
            pnlForm.Controls.Add(lblLocation);
            pnlForm.Controls.Add(txtLocation);
            pnlForm.Location = new Point(20, 460);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(30);
            pnlForm.Size = new Size(1140, 150);
            pnlForm.TabIndex = 1;
            // 
            // lblTableName
            // 
            lblTableName.Font = new Font("Segoe UI", 11F);
            lblTableName.ForeColor = Color.FromArgb(45, 55, 72);
            lblTableName.Location = new Point(30, 30);
            lblTableName.Name = "lblTableName";
            lblTableName.Size = new Size(130, 30);
            lblTableName.TabIndex = 0;
            lblTableName.Text = "Tên bàn:";
            lblTableName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtTableName
            // 
            txtTableName.BorderStyle = BorderStyle.FixedSingle;
            txtTableName.Font = new Font("Segoe UI", 11F);
            txtTableName.Location = new Point(170, 30);
            txtTableName.Name = "txtTableName";
            txtTableName.Size = new Size(250, 27);
            txtTableName.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 11F);
            lblStatus.ForeColor = Color.FromArgb(45, 55, 72);
            lblStatus.Location = new Point(460, 30);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(130, 30);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Trạng thái:";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FlatStyle = FlatStyle.Flat;
            cboStatus.Font = new Font("Segoe UI", 11F);
            cboStatus.Location = new Point(600, 30);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(250, 28);
            cboStatus.TabIndex = 3;
            // 
            // lblCapacity
            // 
            lblCapacity.Font = new Font("Segoe UI", 11F);
            lblCapacity.ForeColor = Color.FromArgb(45, 55, 72);
            lblCapacity.Location = new Point(30, 80);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(130, 30);
            lblCapacity.TabIndex = 4;
            lblCapacity.Text = "Sức chứa:";
            lblCapacity.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numCapacity
            // 
            numCapacity.Font = new Font("Segoe UI", 11F);
            numCapacity.Location = new Point(170, 80);
            numCapacity.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(250, 27);
            numCapacity.TabIndex = 5;
            numCapacity.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblLocation
            // 
            lblLocation.Font = new Font("Segoe UI", 11F);
            lblLocation.ForeColor = Color.FromArgb(45, 55, 72);
            lblLocation.Location = new Point(460, 80);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(130, 30);
            lblLocation.TabIndex = 6;
            lblLocation.Text = "Khu vực:";
            lblLocation.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtLocation
            // 
            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.Font = new Font("Segoe UI", 11F);
            txtLocation.Location = new Point(600, 80);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(250, 27);
            txtLocation.TabIndex = 7;
            // 
            // frmTables
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 252);
            ClientSize = new Size(1198, 898);
            Controls.Add(pnlMain);
            Controls.Add(pnlSearch);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Name = "frmTables";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\U0001fa91 Quản lý Bàn - MilkTea POS";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTables).EndInit();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ResumeLayout(false);
        }
    }
}
