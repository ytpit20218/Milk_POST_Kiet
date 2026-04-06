using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MilkTeaPOS.Models;
using MilkTeaPOS.Services;
using MilkTeaPOS.ViewModels;

namespace MilkTeaPOS
{
    public partial class frmToppings : Form
    {
        private readonly ToppingService _toppingService = new();
        private ToppingViewModel? _selectedTopping;
        private bool _isLoading;

        public frmToppings()
        {
            InitializeComponent();
            SetupDataGridView();
            _ = InitializeDataAsync();
        }

        private async Task InitializeDataAsync()
        {
            _isLoading = true;
            try
            {
                await LoadToppingsAsync();
            }
            finally
            {
                _isLoading = false;
            }
        }

        #region Setup

        private void SetupDataGridView()
        {
            dgvToppings.BackgroundColor = Color.White;
            dgvToppings.BorderStyle = BorderStyle.None;
            dgvToppings.RowHeadersVisible = false;
            dgvToppings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvToppings.MultiSelect = false;
            dgvToppings.AllowUserToAddRows = false;
            dgvToppings.AllowUserToDeleteRows = false;
            dgvToppings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvToppings.RowTemplate.Height = 50;
            dgvToppings.ReadOnly = true;

            dgvToppings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvToppings.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            dgvToppings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvToppings.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvToppings.ColumnHeadersHeight = 45;

            dgvToppings.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvToppings.DefaultCellStyle.BackColor = Color.White;
            dgvToppings.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgvToppings.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);

            dgvToppings.EnableHeadersVisualStyles = false;
            dgvToppings.GridColor = Color.FromArgb(226, 232, 240);
            dgvToppings.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvToppings.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 107, 107);
            dgvToppings.DefaultCellStyle.SelectionForeColor = Color.White;

            // Use manual columns so bool fields render as text (not checkboxes)
            dgvToppings.AutoGenerateColumns = false;
            dgvToppings.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "Tên topping", FillWeight = 24 },
                new DataGridViewTextBoxColumn { Name = "Description", DataPropertyName = "Description", HeaderText = "Mô tả", FillWeight = 30 },
                new DataGridViewTextBoxColumn
                {
                    Name = "Price", DataPropertyName = "Price", HeaderText = "Giá (VNĐ)", FillWeight = 12,
                    DefaultCellStyle = { Format = "#,##0", Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "IsAvailable", DataPropertyName = "IsAvailable", HeaderText = "Có bán", FillWeight = 8,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "CreatedAt", DataPropertyName = "CreatedAt", HeaderText = "Ngày tạo", FillWeight = 13,
                    DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "UpdatedAt", DataPropertyName = "UpdatedAt", HeaderText = "Ngày cập nhật", FillWeight = 13,
                    DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
                }
            );

            dgvToppings.CellFormatting += dgvToppings_CellFormatting;
            dgvToppings.DataError += dgvToppings_DataError;
        }

        #endregion

        #region Load Data

        private async Task LoadToppingsAsync()
        {
            try
            {
                var toppings = await _toppingService.GetAllAsync();
                BindDataGrid(toppings);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi tải dữ liệu topping:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataGrid(List<ToppingViewModel> toppings)
        {
            dgvToppings.DataSource = toppings;
        }

        private void dgvToppings_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            var columns = dgvToppings.Columns;
            if (e.Value == null) return;

            if (columns["IsAvailable"] != null && e.ColumnIndex == columns["IsAvailable"].Index && e.Value is bool val)
            {
                if (val)
                {
                    e.Value = "✓";
                    e.CellStyle.ForeColor = Color.FromArgb(72, 187, 120);
                    e.CellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
                else
                {
                    e.Value = "✗";
                    e.CellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                    e.CellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
                e.FormattingApplied = true;
            }
        }

        private void dgvToppings_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        #endregion

        #region DataGridView Events

        private void dgvToppings_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvToppings.Rows[e.RowIndex].DataBoundItem is not ToppingViewModel topping) return;

            _selectedTopping = new ToppingViewModel
            {
                Id = topping.Id,
                Name = topping.Name,
                Description = topping.Description,
                Price = topping.Price,
                IsAvailable = topping.IsAvailable,
                CreatedAt = topping.CreatedAt,
                UpdatedAt = topping.UpdatedAt
            };

            FillFormData();
        }

        private void FillFormData()
        {
            if (_selectedTopping == null) return;

            txtName.Text = _selectedTopping.Name;
            txtDescription.Text = _selectedTopping.Description ?? string.Empty;
            numPrice.Value = _selectedTopping.Price;
            chkIsAvailable.Checked = _selectedTopping.IsAvailable;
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
                var toppings = await _toppingService.SearchAsync(keyword);
                BindDataGrid(toppings);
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
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("⚠️ Vui lòng nhập tên topping!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (numPrice.Value < 0)
            {
                MessageBox.Show("⚠️ Giá topping phải >= 0!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPrice.Focus();
                return false;
            }

            return true;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var topping = new Topping
                {
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    Price = numPrice.Value,
                    IsAvailable = chkIsAvailable.Checked
                };

                await _toppingService.AddAsync(topping);

                MessageBox.Show("✅ Thêm topping thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadToppingsAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                string errorMsg = $"❌ Lỗi khi thêm topping:\n{ex.Message}";
                if (ex.InnerException != null)
                    errorMsg += $"\n\n📋 Chi tiết:\n{ex.InnerException.Message}";
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object? sender, EventArgs e)
        {
            if (_selectedTopping == null)
            {
                MessageBox.Show("⚠️ Vui lòng chọn topping cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateForm()) return;

            try
            {
                string name = txtName.Text.Trim();
                string description = txtDescription.Text.Trim();
                decimal price = numPrice.Value;
                bool isAvailable = chkIsAvailable.Checked;

                bool updated = await _toppingService.UpdateAsync(_selectedTopping.Id, t =>
                {
                    t.Name = name;
                    t.Description = description;
                    t.Price = price;
                    t.IsAvailable = isAvailable;
                });

                if (!updated)
                {
                    MessageBox.Show("❌ Không tìm thấy topping trong database!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("✅ Cập nhật topping thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadToppingsAsync();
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
            if (_selectedTopping == null)
            {
                MessageBox.Show("⚠️ Vui lòng chọn topping cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var (hasOrders, found) = await _toppingService.CheckBeforeDeleteAsync(_selectedTopping.Id);

                if (!found)
                {
                    MessageBox.Show("❌ Không tìm thấy topping trong database!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (hasOrders)
                {
                    var result = MessageBox.Show(
                        $"⚠️ Topping \"{_selectedTopping.Name}\" đã có trong đơn hàng!\n\n" +
                        "🚫 Không thể xóa cứng topping này.\n\n" +
                        "💡 Bạn có muốn đánh dấu \"Ngừng bán\" (is_available = false) thay vì xóa?",
                        "Không thể xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        await _toppingService.SoftDeleteAsync(_selectedTopping.Id);

                        MessageBox.Show("✅ Đã đánh dấu topping ngừng bán!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        await LoadToppingsAsync();
                        ClearForm();
                    }
                    return;
                }

                var confirmResult = MessageBox.Show(
                    $"🗑️ Bạn có chắc muốn xóa topping \"{_selectedTopping.Name}\"?\n\n" +
                    "⚠️ Hành động này không thể hoàn tác!",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult != DialogResult.Yes) return;

                await _toppingService.HardDeleteAsync(_selectedTopping.Id);

                MessageBox.Show("✅ Xóa topping thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadToppingsAsync();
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
                await LoadToppingsAsync();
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
            txtName.Clear();
            txtDescription.Clear();
            numPrice.Value = 0;
            chkIsAvailable.Checked = true;
            _selectedTopping = null;
        }

        #endregion
    }
}
