using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MilkTeaPOS.Models;
using MilkTeaPOS.Services;
using MilkTeaPOS.ViewModels;

namespace MilkTeaPOS
{
    public partial class frmTables : Form
    {
        private readonly TableService _tableService = new();
        private TableViewModel? _selectedTable;
        private bool _isLoading;

        public frmTables()
        {
            InitializeComponent();
            SetupDataGridView();
            SetupComboBoxes();
            _ = InitializeDataAsync();
        }

        private async Task InitializeDataAsync()
        {
            _isLoading = true;
            try
            {
                await LoadTablesAsync();
            }
            finally
            {
                _isLoading = false;
            }
        }

        #region Setup

        private void SetupDataGridView()
        {
            dgvTables.BackgroundColor = Color.White;
            dgvTables.BorderStyle = BorderStyle.None;
            dgvTables.RowHeadersVisible = false;
            dgvTables.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTables.MultiSelect = false;
            dgvTables.AllowUserToAddRows = false;
            dgvTables.AllowUserToDeleteRows = false;
            dgvTables.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTables.RowTemplate.Height = 50;
            dgvTables.ReadOnly = true;

            dgvTables.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvTables.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            dgvTables.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTables.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTables.ColumnHeadersHeight = 45;

            dgvTables.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvTables.DefaultCellStyle.BackColor = Color.White;
            dgvTables.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgvTables.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);

            dgvTables.EnableHeadersVisualStyles = false;
            dgvTables.GridColor = Color.FromArgb(226, 232, 240);
            dgvTables.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTables.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 107, 107);
            dgvTables.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvTables.AutoGenerateColumns = false;
            dgvTables.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "Tên bàn", FillWeight = 20 },
                new DataGridViewTextBoxColumn
                {
                    Name = "Status", DataPropertyName = "Status", HeaderText = "Trạng thái", FillWeight = 14,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Capacity", DataPropertyName = "Capacity", HeaderText = "Sức chứa", FillWeight = 10,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn { Name = "Location", DataPropertyName = "Location", HeaderText = "Khu vực", FillWeight = 14 },
                new DataGridViewTextBoxColumn
                {
                    Name = "CreatedAt", DataPropertyName = "CreatedAt", HeaderText = "Ngày tạo", FillWeight = 14,
                    DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "UpdatedAt", DataPropertyName = "UpdatedAt", HeaderText = "Ngày cập nhật", FillWeight = 14,
                    DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
                }
            );

            dgvTables.CellFormatting += dgvTables_CellFormatting;
            dgvTables.DataError += dgvTables_DataError;
        }

        private void SetupComboBoxes()
        {
            // Status combo for form input
            cboStatus.Items.Clear();
            cboStatus.Items.Add("available");
            cboStatus.Items.Add("occupied");
            cboStatus.Items.Add("reserved");
            cboStatus.Items.Add("maintenance");
            cboStatus.SelectedIndex = 0;

            // Status filter combo for search
            cboStatusFilter.Items.Clear();
            cboStatusFilter.Items.Add("-- Tất cả --");
            cboStatusFilter.Items.Add("available");
            cboStatusFilter.Items.Add("occupied");
            cboStatusFilter.Items.Add("reserved");
            cboStatusFilter.Items.Add("maintenance");
            cboStatusFilter.SelectedIndex = 0;
        }

        #endregion

        #region Load Data

        private async Task LoadTablesAsync()
        {
            try
            {
                var tables = await _tableService.GetAllAsync();
                BindDataGrid(tables);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi tải dữ liệu bàn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataGrid(List<TableViewModel> tables)
        {
            dgvTables.DataSource = tables;
        }

        private void dgvTables_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;

            if (dgvTables.Columns["Status"] != null && e.ColumnIndex == dgvTables.Columns["Status"].Index)
            {
                var status = e.Value?.ToString();
                switch (status)
                {
                    case "available":
                        e.CellStyle.ForeColor = Color.FromArgb(72, 187, 120);
                        break;
                    case "occupied":
                        e.CellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                        break;
                    case "reserved":
                        e.CellStyle.ForeColor = Color.FromArgb(255, 153, 0);
                        break;
                    case "maintenance":
                        e.CellStyle.ForeColor = Color.FromArgb(108, 117, 125);
                        break;
                }
                e.CellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            }
        }

        private void dgvTables_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        #endregion

        #region DataGridView Events

        private void dgvTables_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvTables.Rows[e.RowIndex].DataBoundItem is not TableViewModel table) return;

            _selectedTable = new TableViewModel
            {
                Id = table.Id,
                Name = table.Name,
                Status = table.Status,
                Capacity = table.Capacity,
                Location = table.Location,
                CreatedAt = table.CreatedAt,
                UpdatedAt = table.UpdatedAt
            };

            FillFormData();
        }

        private void FillFormData()
        {
            if (_selectedTable == null) return;

            txtTableName.Text = _selectedTable.Name;

            for (int i = 0; i < cboStatus.Items.Count; i++)
            {
                if (cboStatus.Items[i].ToString() == _selectedTable.Status)
                {
                    cboStatus.SelectedIndex = i;
                    break;
                }
            }

            numCapacity.Value = Math.Max(numCapacity.Minimum, Math.Min(numCapacity.Maximum, _selectedTable.Capacity));
            txtLocation.Text = _selectedTable.Location ?? string.Empty;
        }

        #endregion

        #region Search & Filter

        private void txtSearch_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                _ = PerformSearchAsync();
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            _ = PerformSearchAsync();
        }

        private async Task PerformSearchAsync()
        {
            try
            {
                var keyword = txtSearch.Text.Trim();
                var status = cboStatusFilter.SelectedIndex > 0
                    ? cboStatusFilter.SelectedItem?.ToString()
                    : null;
                var location = txtLocationFilter.Text.Trim();

                var tables = await _tableService.SearchAsync(
                    string.IsNullOrWhiteSpace(keyword) ? null : keyword,
                    status,
                    string.IsNullOrWhiteSpace(location) ? null : location);

                BindDataGrid(tables);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi tìm kiếm:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region CRUD

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtTableName.Text))
            {
                MessageBox.Show("⚠️ Vui lòng nhập tên bàn!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTableName.Focus();
                return false;
            }

            if (numCapacity.Value < 1)
            {
                MessageBox.Show("⚠️ Sức chứa phải >= 1!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numCapacity.Focus();
                return false;
            }

            if (cboStatus.SelectedIndex < 0)
            {
                MessageBox.Show("⚠️ Vui lòng chọn trạng thái!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboStatus.Focus();
                return false;
            }

            return true;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var name = txtTableName.Text.Trim();

                // Check duplicate name
                var exists = await _tableService.IsNameExistsAsync(name);
                if (exists)
                {
                    MessageBox.Show($"⚠️ Tên bàn \"{name}\" đã tồn tại!", "Trùng tên",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTableName.Focus();
                    return;
                }

                var statusStr = cboStatus.SelectedItem?.ToString() ?? "available";
                Enum.TryParse<TableStatus>(statusStr, out var statusEnum);

                var table = new Table
                {
                    Name = name,
                    Status = statusEnum,
                    Capacity = (int)numCapacity.Value,
                    Location = txtLocation.Text.Trim()
                };

                await _tableService.AddAsync(table);

                MessageBox.Show("✅ Thêm bàn thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadTablesAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                string errorMsg = $"❌ Lỗi khi thêm bàn:\n{ex.Message}";
                if (ex.InnerException != null)
                    errorMsg += $"\n\n📋 Chi tiết:\n{ex.InnerException.Message}";
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object? sender, EventArgs e)
        {
            if (_selectedTable == null)
            {
                MessageBox.Show("⚠️ Vui lòng chọn bàn cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateForm()) return;

            try
            {
                var name = txtTableName.Text.Trim();

                // Check duplicate name (excluding current)
                var exists = await _tableService.IsNameExistsAsync(name, _selectedTable.Id);
                if (exists)
                {
                    MessageBox.Show($"⚠️ Tên bàn \"{name}\" đã tồn tại!", "Trùng tên",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTableName.Focus();
                    return;
                }

                var statusStr = cboStatus.SelectedItem?.ToString() ?? "available";
                Enum.TryParse<TableStatus>(statusStr, out var statusEnum);
                int capacity = (int)numCapacity.Value;
                string location = txtLocation.Text.Trim();

                bool updated = await _tableService.UpdateAsync(_selectedTable.Id, t =>
                {
                    t.Name = name;
                    t.Status = statusEnum;
                    t.Capacity = capacity;
                    t.Location = location;
                });

                if (!updated)
                {
                    MessageBox.Show("❌ Không tìm thấy bàn trong database!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("✅ Cập nhật bàn thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadTablesAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                string errorMsg = $"❌ Lỗi khi cập nhật:\n{ex.Message}";
                if (ex.InnerException != null)
                    errorMsg += $"\n\n📋 Chi tiết:\n{ex.InnerException.Message}";
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedTable == null)
            {
                MessageBox.Show("⚠️ Vui lòng chọn bàn cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var (hasOrders, found) = await _tableService.CheckBeforeDeleteAsync(_selectedTable.Id);

                if (!found)
                {
                    MessageBox.Show("❌ Không tìm thấy bàn trong database!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (hasOrders)
                {
                    MessageBox.Show(
                        $"⚠️ Bàn \"{_selectedTable.Name}\" đã phát sinh đơn hàng!\n\n" +
                        "🚫 Không thể xóa bàn này vì đã có dữ liệu đơn hàng liên quan.\n\n" +
                        "💡 Hãy xóa hoặc chuyển các đơn hàng trước khi xóa bàn.",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var confirmResult = MessageBox.Show(
                    $"🗑️ Bạn có chắc muốn xóa bàn \"{_selectedTable.Name}\"?\n\n" +
                    "⚠️ Hành động này không thể hoàn tác!",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult != DialogResult.Yes) return;

                await _tableService.HardDeleteAsync(_selectedTable.Id);

                MessageBox.Show("✅ Xóa bàn thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadTablesAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                string errorMsg = $"❌ Lỗi khi xóa:\n{ex.Message}";
                if (ex.InnerException != null)
                    errorMsg += $"\n\n📋 Chi tiết:\n{ex.InnerException.Message}";
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            _isLoading = true;
            try
            {
                txtSearch.Clear();
                txtLocationFilter.Clear();
                cboStatusFilter.SelectedIndex = 0;
                await LoadTablesAsync();
                ClearForm();
            }
            finally
            {
                _isLoading = false;
            }
        }

        #endregion

        #region Helpers

        private void ClearForm()
        {
            txtTableName.Clear();
            cboStatus.SelectedIndex = 0;
            numCapacity.Value = 2;
            txtLocation.Clear();
            _selectedTable = null;
        }

        #endregion
    }
}
