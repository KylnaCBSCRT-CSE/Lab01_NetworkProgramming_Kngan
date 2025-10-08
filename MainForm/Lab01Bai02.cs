using System;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Lab01Bai02 : Form
    {
        public Lab01Bai02()
        {
            InitializeComponent();
        }

        // Sự kiện khi form được tải
        private void Lab01Bai02_Load(object sender, EventArgs e)
        {
            // Có thể để trống hoặc thiết lập mặc định nếu muốn
        }

        // Sự kiện khi bấm nút TÌM
        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy 3 số người dùng nhập vào
                double so1 = double.Parse(txtSo1.Text);
                double so2 = double.Parse(txtSo2.Text);
                double so3 = double.Parse(txtSo3.Text);

                double max = so1;
                double min = so1;

                // Tìm số lớn nhất
                if (so2 > max)
                    max = so2;
                if (so3 > max)
                    max = so3;

                // Tìm số nhỏ nhất
                if (so2 < min)
                    min = so2;
                if (so3 < min)
                    min = so3;

                // Hiển thị kết quả
                txtMax.Text = max.ToString();
                txtMin.Text = min.ToString();
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập các số hợp lệ!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện khi bấm nút XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSo1.Clear();
            txtSo2.Clear();
            txtSo3.Clear();
            txtMax.Clear();
            txtMin.Clear();
            txtSo1.Focus();
        }

        // Sự kiện khi bấm nút THOÁT
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
