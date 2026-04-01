using System;
using System.Data;
using System.Windows.Forms;
using HETHONGTINHNHUANBUT.DAL;

namespace HETHONGTINHNHUANBUT
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void username_TextChanged(object sender, EventArgs e)
        {
        }

        private void password_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtUsername.Text.Trim();
            string matKhau = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Đồng chí nhập thiếu tài khoản hoặc mật khẩu rồi kìa!",
                    "Nhắc nhở nhẹ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "SELECT UserId, Password, GroupID, privelege, fullname FROM dbo.gUser WHERE UserId = @UserId";
                DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { tenDangNhap });

                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Ủa, tài khoản hoặc mật khẩu không đúng rồi nha! Đồng chí kiểm tra lại xem.",
                        "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = data.Rows[0];
                string dbPassword = row["Password"] == DBNull.Value ? "" : row["Password"].ToString().Trim();
                string hashedInput = HashHelper.ComputeSha256(matKhau);

                bool dangNhapThanhCong;
                bool canNangCapHash = false;

                if (HashHelper.IsSha256Hash(dbPassword))
                {
                    dangNhapThanhCong = string.Equals(dbPassword, hashedInput, StringComparison.OrdinalIgnoreCase);
                }
                else
                {
                    dangNhapThanhCong =
                        string.Equals(dbPassword, matKhau, StringComparison.Ordinal) ||
                        string.Equals(dbPassword, matKhau, StringComparison.OrdinalIgnoreCase);

                    canNangCapHash = dangNhapThanhCong;
                }

                if (!dangNhapThanhCong)
                {
                    MessageBox.Show("Ủa, tài khoản hoặc mật khẩu không đúng rồi nha! Đồng chí kiểm tra lại xem.",
                        "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (canNangCapHash)
                {
                    string updateQuery = "UPDATE dbo.gUser SET Password = @Password WHERE UserId = @UserId";
                    DataProvider.Instance.ExecuteNonQuery(updateQuery, new object[] { hashedInput, tenDangNhap });
                }

                string hoTen = row["fullname"] == DBNull.Value ? "" : row["fullname"].ToString().Trim();
                string groupID = row["GroupID"] == DBNull.Value ? "" : row["GroupID"].ToString().Trim();
                string privilege = row["privelege"] == DBNull.Value ? "" : row["privelege"].ToString().Trim();

                if (string.IsNullOrEmpty(hoTen))
                    hoTen = tenDangNhap;

                this.Hide();

                FrmTrangChinh frm = new FrmTrangChinh();
                frm.currentUserName = hoTen;
                frm.currentGroupID = groupID;
                frm.currentPrivilege = privilege;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormRegister frmDK = new FormRegister();
            frmDK.Show();
        }

        private void txtusername_Click(object sender, EventArgs e)
        {
        }
    }
}
