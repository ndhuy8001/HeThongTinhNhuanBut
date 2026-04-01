using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HETHONGTINHNHUANBUT.DAL;

namespace HETHONGTINHNHUANBUT
{
    public partial class FrmTacGia : Form
    {
        private bool isEditing = false;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private DataTable dtTacGiaGoc;

        public FrmTacGia()
        {
            InitializeComponent();
        }

        private void FrmTacGia_Load(object sender, EventArgs e)
        {
            LoadData();

            dgvTacGia.DefaultCellStyle.Font = new System.Drawing.Font("VNI-Times", 10.2F);
            dgvTacGia.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("VNI-Times", 10.2F);

            InitializeSearchControls();
            SetFormState(false);
        }

        private void InitializeSearchControls()
        {
            if (lblTimKiem != null || txtTimKiem != null)
                return;

            lblTimKiem = new Label();
            lblTimKiem.AutoSize = true;
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.Location = new Point(btnThem.Left, btnThem.Bottom + 20);
            lblTimKiem.BackColor = Color.Transparent;

            txtTimKiem = new TextBox();
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Size = new Size(260, 30);
            txtTimKiem.Location = new Point(lblTimKiem.Right + 10, btnThem.Bottom + 15);
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            this.Controls.Add(lblTimKiem);
            this.Controls.Add(txtTimKiem);
            lblTimKiem.BringToFront();
            txtTimKiem.BringToFront();

            dgvTacGia.Top = txtTimKiem.Bottom + 15;
            dgvTacGia.Height = this.ClientSize.Height - dgvTacGia.Top - 25;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        
        private void ApplySearchFilter()
        {
            try
            {
                if (dtTacGiaGoc == null)
                    return;

                string keyword = txtTimKiem == null ? "" : txtTimKiem.Text.Trim();
                string normalizedKeyword = NormalizeForSearch(keyword);

                if (string.IsNullOrWhiteSpace(normalizedKeyword))
                {
                    dgvTacGia.DataSource = dtTacGiaGoc;
                    ApplyGridFormatting();
                    return;
                }

                DataTable filteredTable = dtTacGiaGoc.Clone();

                foreach (DataRow row in dtTacGiaGoc.Rows)
                {
                    string maso = row["Maso"] == DBNull.Value ? "" : row["Maso"].ToString();
                    string hoten = row["Hoten"] == DBNull.Value ? "" : row["Hoten"].ToString();
                    string diachi = row["Diachi"] == DBNull.Value ? "" : row["Diachi"].ToString();
                    string dienthoai = row["Dienthoai"] == DBNull.Value ? "" : row["Dienthoai"].ToString();

                    if (IsFlexibleMatch(maso, normalizedKeyword) ||
                        IsFlexibleMatch(hoten, normalizedKeyword) ||
                        IsFlexibleMatch(diachi, normalizedKeyword) ||
                        IsFlexibleMatch(dienthoai, normalizedKeyword))
                    {
                        filteredTable.ImportRow(row);
                    }
                }

                dgvTacGia.DataSource = filteredTable;
                ApplyGridFormatting();
            }
            catch
            {
            }
        }

        private bool IsFlexibleMatch(string source, string normalizedKeyword)
        {
            string normalizedSource = NormalizeForSearch(source);

            if (string.IsNullOrWhiteSpace(normalizedKeyword))
                return true;

            if (normalizedSource.Contains(normalizedKeyword))
                return true;

            string[] words = normalizedSource.Split(new char[] { ' ', ',', '.', ';', ':', '-', '_', '/', '\\', '(', ')', '[', ']', '{', '}' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                if (word.Contains(normalizedKeyword))
                    return true;

                if (IsSubsequence(normalizedKeyword, word))
                    return true;
            }

            return false;
        }

        private bool IsSubsequence(string keyword, string source)
        {
            if (string.IsNullOrEmpty(keyword))
                return true;

            if (string.IsNullOrEmpty(source))
                return false;

            int i = 0;
            int j = 0;

            while (i < keyword.Length && j < source.Length)
            {
                if (keyword[i] == source[j])
                    i++;

                j++;
            }

            return i == keyword.Length;
        }

        private string NormalizeForSearch(string text)
        {
            string normalized = RemoveVietnameseSigns(text).ToLowerInvariant();

            while (normalized.Contains("  "))
                normalized = normalized.Replace("  ", " ");

            return normalized.Trim();
        }

        private string RemoveVietnameseSigns(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            string normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            foreach (char c in normalized)
            {
                System.Globalization.UnicodeCategory uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            string result = sb.ToString()
                              .Replace('đ', 'd')
                              .Replace('Đ', 'D')
                              .Normalize(System.Text.NormalizationForm.FormC);

            // Hỗ trợ dữ liệu tiếng Việt cũ kiểu VNI/TCVN hiển thị như: Nguyeãn, Coâng, Tuaán...
            result = result.Replace("uyea", "uyen")
                           .Replace("uya", "uya")
                           .Replace("oa", "o")
                           .Replace("uaa", "uan")
                           .Replace("uynh", "huynh").Replace("hhuynh", "huynh");

            return result;
        }

        private void ApplyGridFormatting()
        {
            if (dgvTacGia.Columns["Maso"] != null)
                dgvTacGia.Columns["Maso"].HeaderText = "Mã tác giả";

            if (dgvTacGia.Columns["Hoten"] != null)
                dgvTacGia.Columns["Hoten"].HeaderText = "Họ tên";

            if (dgvTacGia.Columns["Diachi"] != null)
                dgvTacGia.Columns["Diachi"].HeaderText = "Địa chỉ";

            if (dgvTacGia.Columns["Dienthoai"] != null)
                dgvTacGia.Columns["Dienthoai"].HeaderText = "Điện thoại";

            dgvTacGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadData()
        {
            try
            {
                string sql = "SELECT Maso, Hoten, Diachi, Dienthoai FROM TacGia";
                dtTacGiaGoc = DataProvider.Instance.ExecuteQuery(sql);
                dgvTacGia.DataSource = dtTacGiaGoc;
                ApplyGridFormatting();
                ApplySearchFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaTacGia.Text))
            {
                MessageBox.Show("Vui lòng nhập mã tác giả.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaTacGia.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenTacGia.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tác giả.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTacGia.Focus();
                return false;
            }

            return true;
        }

        private void ClearInput()
        {
            txtMaTacGia.Clear();
            txtTenTacGia.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
        }

        private void SetFormState(bool editing)
        {
            isEditing = editing;
            txtMaTacGia.Enabled = !editing;

            if (!editing)
            {
                ClearInput();
                txtMaTacGia.Focus();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            SetFormState(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string checkSql = "SELECT COUNT(*) FROM TacGia WHERE Maso = @Maso";
                int count = Convert.ToInt32(
                    DataProvider.Instance.ExecuteScalar(checkSql, new object[] { txtMaTacGia.Text.Trim() })
                );

                if (count > 0)
                {
                    MessageBox.Show("Mã tác giả này đã tồn tại. Vui lòng dùng nút Sửa nếu muốn cập nhật.",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string insertSql = @"
                    INSERT INTO TacGia (Maso, Hoten, Diachi, Dienthoai)
                    VALUES (@Maso, @Hoten, @Diachi, @Dienthoai)";

                int result = DataProvider.Instance.ExecuteNonQuery(
                    insertSql,
                    new object[]
                    {
                        txtMaTacGia.Text.Trim(),
                        txtTenTacGia.Text.Trim(),
                        txtDiaChi.Text.Trim(),
                        txtDienThoai.Text.Trim()
                    });

                if (result > 0)
                {
                    MessageBox.Show("Thêm tác giả thành công.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    SetFormState(false);
                }
                else
                {
                    MessageBox.Show("Không thể thêm tác giả.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string updateSql = @"
                    UPDATE TacGia
                    SET Hoten = @Hoten,
                        Diachi = @Diachi,
                        Dienthoai = @Dienthoai
                    WHERE Maso = @Maso";

                int result = DataProvider.Instance.ExecuteNonQuery(
                    updateSql,
                    new object[]
                    {
                        txtTenTacGia.Text.Trim(),
                        txtDiaChi.Text.Trim(),
                        txtDienThoai.Text.Trim(),
                        txtMaTacGia.Text.Trim()
                    });

                if (result > 0)
                {
                    MessageBox.Show("Cập nhật thành công.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    SetFormState(false);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tác giả để cập nhật.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dữ liệu:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTacGia.Text))
            {
                MessageBox.Show("Vui lòng chọn tác giả cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa tác giả này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr != DialogResult.Yes)
                return;

            try
            {
                string deleteSql = "DELETE FROM TacGia WHERE Maso = @Maso";

                int result = DataProvider.Instance.ExecuteNonQuery(
                    deleteSql,
                    new object[] { txtMaTacGia.Text.Trim() });

                if (result > 0)
                {
                    MessageBox.Show("Xóa tác giả thành công.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    SetFormState(false);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tác giả để xóa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa tác giả vì có dữ liệu liên quan hoặc có lỗi xảy ra.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetFormState(false);
        }

        private void dgvTacGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTacGia.Rows[e.RowIndex].Cells["Maso"].Value == null)
                return;

            DataGridViewRow row = dgvTacGia.Rows[e.RowIndex];

            txtMaTacGia.Text = row.Cells["Maso"].Value?.ToString() ?? "";
            txtTenTacGia.Text = row.Cells["Hoten"].Value?.ToString() ?? "";
            txtDiaChi.Text = row.Cells["Diachi"].Value?.ToString() ?? "";
            txtDienThoai.Text = row.Cells["Dienthoai"].Value?.ToString() ?? "";

            SetFormState(true);
        }

        private void dgvTacGia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvTacGia_CellClick(sender, e);
        }

        private void lbDiaChi_Click(object sender, EventArgs e)
        {
        }

        private void txtMaTacGia_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtDiaChi_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
