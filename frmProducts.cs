using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MilkTeaPOS.Models;
using MilkTeaPOS.Services;
using MilkTeaPOS.ViewModels;

namespace MilkTeaPOS
{
    public partial class frmProducts : Form
    {
        private readonly ProductService _productService = new();
        private ProductViewModel? _selectedProduct;
        private bool _isLoading;

        public frmProducts()
        {
            InitializeComponent();
            SetupDataGridView();
            _ = InitializeDataAsync();
        }

        /// <summary>
        /// Loads categories first (awaited), then products.
        /// The _isLoading flag prevents cboFilterCategory_SelectedIndexChanged
        /// from triggering a concurrent search while categories are being set.
        /// </summary>
        private async Task InitializeDataAsync()
        {
            _isLoading = true;
            try
            {
                await LoadCategoriesAsync();
                await LoadProductsAsync();
            }
            finally
            {
                _isLoading = false;
            }
        }

        #region Setup

        private void SetupDataGridView()
        {
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.RowTemplate.Height = 50;
            dgvProducts.ReadOnly = true;

            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.ColumnHeadersHeight = 45;

            dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvProducts.DefaultCellStyle.BackColor = Color.White;
            dgvProducts.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);

            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.GridColor = Color.FromArgb(226, 232, 240);
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 107, 107);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.White;

            // Use manual columns so bool fields render as text (not checkboxes)
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", Visible = false },
                new DataGridViewTextBoxColumn { Name = "CategoryId", DataPropertyName = "CategoryId", Visible = false },
                new DataGridViewTextBoxColumn { Name = "ImageUrl", DataPropertyName = "ImageUrl", Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "Tên sản phẩm", FillWeight = 20 },
                new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Danh mục", FillWeight = 15 },
                new DataGridViewTextBoxColumn
                {
                    Name = "BasePrice", DataPropertyName = "BasePrice", HeaderText = "Giá (VNĐ)", FillWeight = 12,
                    DefaultCellStyle = { Format = "#,##0", Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn { Name = "Description", DataPropertyName = "Description", HeaderText = "Mô tả", FillWeight = 20 },
                new DataGridViewTextBoxColumn
                {
                    Name = "IsAvailable", DataPropertyName = "IsAvailable", HeaderText = "Có bán", FillWeight = 8,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "IsFeatured", DataPropertyName = "IsFeatured", HeaderText = "Nổi bật", FillWeight = 8,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "PreparationTime", DataPropertyName = "PreparationTime", HeaderText = "TG (phút)", FillWeight = 8,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "CreatedAt", DataPropertyName = "CreatedAt", HeaderText = "Ngày tạo", FillWeight = 12,
                    DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
                }
            );

            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
            dgvProducts.DataError += dgvProducts_DataError;
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await _productService.GetCategoriesAsync();

                cboCategory.DataSource = new List<CategoryViewModel>(categories);
                cboCategory.DisplayMember = "Name";
                cboCategory.ValueMember = "Id";
                cboCategory.SelectedIndex = -1;

                var filterList = new List<CategoryViewModel>
                {
                    new() { Id = Guid.Empty, Name = "-- Tất cả --" }
                };
                filterList.AddRange(categories);

                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "Name";
                cboFilterCategory.ValueMember = "Id";
                cboFilterCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi tải danh mục:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Load Data

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await _productService.GetAllAsync();
                BindDataGrid(products);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi tải dữ liệu sản phẩm:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataGrid(List<ProductViewModel> products)
        {
            dgvProducts.DataSource = products;
        }

        private void dgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            var columns = dgvProducts.Columns;
            if (e.Value == null) return;

            bool isBoolColumn = (columns["IsAvailable"] != null && e.ColumnIndex == columns["IsAvailable"].Index)
                             || (columns["IsFeatured"] != null && e.ColumnIndex == columns["IsFeatured"].Index);

            if (isBoolColumn && e.Value is bool val)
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

        private void dgvProducts_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        #endregion

        #region DataGridView Events

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductViewModel product) return;

            _selectedProduct = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                CategoryId = product.CategoryId,
                CategoryName = product.CategoryName,
                BasePrice = product.BasePrice,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                IsAvailable = product.IsAvailable,
                IsFeatured = product.IsFeatured,
                PreparationTime = product.PreparationTime
            };

            FillFormData();
        }

        private void FillFormData()
        {
            if (_selectedProduct == null) return;

            txtName.Text = _selectedProduct.Name;
            cboCategory.SelectedValue = _selectedProduct.CategoryId;
            numBasePrice.Value = _selectedProduct.BasePrice;
            txtDescription.Text = _selectedProduct.Description ?? string.Empty;
            txtImageUrl.Text = _selectedProduct.ImageUrl ?? string.Empty;
            chkIsAvailable.Checked = _selectedProduct.IsAvailable;
            chkIsFeatured.Checked = _selectedProduct.IsFeatured;
            numPreparationTime.Value = _selectedProduct.PreparationTime ?? 5;

            if (!string.IsNullOrEmpty(_selectedProduct.ImageUrl))
            {
                string fullPath = _selectedProduct.ImageUrl;
                if (!Path.IsPathRooted(_selectedProduct.ImageUrl))
                {
                    string projectPath = AppDomain.CurrentDomain.BaseDirectory;
                    fullPath = Path.Combine(projectPath, _selectedProduct.ImageUrl);
                }
                LoadImagePreview(fullPath);
            }
            else
            {
                picPreview.Image = null;
            }
        }

        private void LoadImagePreview(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                picPreview.Image = null;
                return;
            }

            try
            {
                string fullPath = imageUrl;
                if (!Path.IsPathRooted(imageUrl))
                {
                    string projectPath = AppDomain.CurrentDomain.BaseDirectory;
                    fullPath = Path.Combine(projectPath, imageUrl);
                }

                if (File.Exists(fullPath))
                {
                    picPreview.Image = Image.FromFile(fullPath);
                }
                else
                {
                    picPreview.ImageLocation = imageUrl;
                }
            }
            catch
            {
                picPreview.Image = null;
            }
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

        private void cboFilterCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            _ = PerformSearchAsync();
        }

        private async Task PerformSearchAsync()
        {
            var searchText = txtSearch.Text.Trim();
            Guid? filterCategoryId = null;

            if (cboFilterCategory.SelectedValue is Guid catId && catId != Guid.Empty)
            {
                filterCategoryId = catId;
            }

            try
            {
                var products = await _productService.SearchAsync(searchText, filterCategoryId);
                BindDataGrid(products);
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
                MessageBox.Show("⚠️ Vui lòng nhập tên sản phẩm!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedValue == null)
            {
                MessageBox.Show("⚠️ Vui lòng chọn danh mục!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCategory.Focus();
                return false;
            }

            if (numBasePrice.Value <= 0)
            {
                MessageBox.Show("⚠️ Giá sản phẩm phải lớn hơn 0!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numBasePrice.Focus();
                return false;
            }

            if (numPreparationTime.Value <= 0)
            {
                MessageBox.Show("⚠️ Thời gian chuẩn bị phải lớn hơn 0!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPreparationTime.Focus();
                return false;
            }

            return true;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var product = new Product
                {
                    Name = txtName.Text.Trim(),
                    CategoryId = (Guid)cboCategory.SelectedValue!,
                    BasePrice = numBasePrice.Value,
                    Description = txtDescription.Text.Trim(),
                    ImageUrl = txtImageUrl.Text.Trim(),
                    IsAvailable = chkIsAvailable.Checked,
                    IsFeatured = chkIsFeatured.Checked,
                    PreparationTime = (int)numPreparationTime.Value
                };

                await _productService.AddAsync(product);

                MessageBox.Show("✅ Thêm sản phẩm thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadProductsAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                string errorMsg = $"❌ Lỗi khi thêm sản phẩm:\n{ex.Message}";
                if (ex.InnerException != null)
                    errorMsg += $"\n\n📋 Chi tiết:\n{ex.InnerException.Message}";
                MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("⚠️ Vui lòng chọn sản phẩm cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateForm()) return;

            try
            {
                string name = txtName.Text.Trim();
                Guid categoryId = (Guid)cboCategory.SelectedValue!;
                decimal basePrice = numBasePrice.Value;
                string description = txtDescription.Text.Trim();
                string imageUrl = txtImageUrl.Text.Trim();
                bool isAvailable = chkIsAvailable.Checked;
                bool isFeatured = chkIsFeatured.Checked;
                int prepTime = (int)numPreparationTime.Value;

                bool updated = await _productService.UpdateAsync(_selectedProduct.Id, p =>
                {
                    p.Name = name;
                    p.CategoryId = categoryId;
                    p.BasePrice = basePrice;
                    p.Description = description;
                    p.ImageUrl = imageUrl;
                    p.IsAvailable = isAvailable;
                    p.IsFeatured = isFeatured;
                    p.PreparationTime = prepTime;
                });

                if (!updated)
                {
                    MessageBox.Show("❌ Không tìm thấy sản phẩm trong database!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("✅ Cập nhật sản phẩm thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadProductsAsync();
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
            if (_selectedProduct == null)
            {
                MessageBox.Show("⚠️ Vui lòng chọn sản phẩm cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var (hasOrders, found) = await _productService.CheckBeforeDeleteAsync(_selectedProduct.Id);

                if (!found)
                {
                    MessageBox.Show("❌ Không tìm thấy sản phẩm trong database!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (hasOrders)
                {
                    var result = MessageBox.Show(
                        $"⚠️ Sản phẩm \"{_selectedProduct.Name}\" đã có trong đơn hàng!\n\n" +
                        "🚫 Không thể xóa cứng sản phẩm này.\n\n" +
                        "💡 Bạn có muốn đánh dấu \"Ngừng bán\" (is_available = false) thay vì xóa?",
                        "Không thể xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        await _productService.SoftDeleteAsync(_selectedProduct.Id);

                        MessageBox.Show("✅ Đã đánh dấu sản phẩm ngừng bán!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        await LoadProductsAsync();
                        ClearForm();
                    }
                    return;
                }

                var confirmResult = MessageBox.Show(
                    $"🗑️ Bạn có chắc muốn xóa sản phẩm \"{_selectedProduct.Name}\"?\n\n" +
                    "⚠️ Hành động này không thể hoàn tác!",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult != DialogResult.Yes) return;

                await _productService.HardDeleteAsync(_selectedProduct.Id);

                MessageBox.Show("✅ Xóa sản phẩm thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadProductsAsync();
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
                cboFilterCategory.SelectedIndex = 0;
                await LoadProductsAsync();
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
            cboCategory.SelectedIndex = -1;
            numBasePrice.Value = 0;
            txtDescription.Clear();
            txtImageUrl.Clear();
            chkIsAvailable.Checked = true;
            chkIsFeatured.Checked = false;
            numPreparationTime.Value = 5;
            picPreview.Image = null;
            _selectedProduct = null;
        }

        private void btnBrowseImage_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.webp|All Files|*.*";
            ofd.Title = "Chọn hình ảnh sản phẩm";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(ofd.FileName);
                string projectPath = AppDomain.CurrentDomain.BaseDirectory;
                string imagesFolder = Path.Combine(projectPath, "Images");

                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                string extension = Path.GetExtension(fileName);
                string newFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{timestamp}{extension}";
                string destPath = Path.Combine(imagesFolder, newFileName);

                File.Copy(ofd.FileName, destPath, true);

                string relativePath = Path.Combine("Images", newFileName);
                txtImageUrl.Text = relativePath;

                LoadImagePreview(destPath);
            }
        }

        #endregion
    }
}
