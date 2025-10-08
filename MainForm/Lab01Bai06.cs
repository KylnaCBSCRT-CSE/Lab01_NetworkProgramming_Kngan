using System;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Lab01Bai06 : Form
    {
        public Lab01Bai06()
        {
            InitializeComponent();
            this.Load += Lab01Bai06_Load;
        }

        // Khi form load
        private void Lab01Bai06_Load(object sender, EventArgs e)
        {
            cboChucNang.Items.Clear();
            cboChucNang.Items.Add("Bảng cửu chương");
            cboChucNang.Items.Add("Tính toán giá trị");
            cboChucNang.SelectedIndex = -1;
        }

        // Nút Tính
        private void btnTinh_Click(object sender, EventArgs e)
        {
            txtKetQua.Clear();

            // Kiểm tra nhập dữ liệu hợp lệ
            if (!int.TryParse(txtA.Text, out int A) || !int.TryParse(txtB.Text, out int B))
            {
                MessageBox.Show("Vui lòng nhập đúng số nguyên A và B!", "Lỗi nhập liệu");
                return;
            }

            if (cboChucNang.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn chức năng!", "Thiếu lựa chọn");
                return;
            }

            string chucNang = cboChucNang.SelectedItem.ToString();

            // --- BẢNG CỬU CHƯƠNG ---
            if (chucNang == "Bảng cửu chương")
            {
                int start = Math.Min(A, B);
                int end = Math.Max(A, B);

                for (int i = start; i <= end; i++)
                {
                    txtKetQua.AppendText($"Bảng cửu chương {i}:\r\n");
                    for (int j = 1; j <= 10; j++)
                    {
                        txtKetQua.AppendText($"{i} x {j} = {i * j}\r\n");
                    }
                    txtKetQua.AppendText("\r\n");
                }
            }

            // --- TÍNH TOÁN GIÁ TRỊ ---
            else if (chucNang == "Tính toán giá trị")
            {
                int n = A - B;

                if (n < 0)
                {
                    MessageBox.Show("(A - B) phải >= 0 để tính giai thừa!", "Lỗi toán học");
                    return;
                }

                try
                {
                    checked
                    {
                        // (A - B)!
                        long fact = 1;
                        for (int i = 2; i <= n; i++)
                            fact *= i;

                        txtKetQua.AppendText($"(A - B)! = {fact}\r\n");

                        // S = A^1 + A^2 + ... + A^B
                        if (B < 1)
                        {
                            txtKetQua.AppendText("B phải >= 1 để tính tổng S = A^1 + A^2 + ... + A^B");
                        }
                        else
                        {
                            long S = 0;
                            long pow = 1;

                            for (int i = 1; i <= B; i++)
                            {
                                pow = checked(pow * A); // lũy thừa
                                S = checked(S + pow);    // cộng vào tổng
                            }

                            txtKetQua.AppendText($"Tổng S = A^1 + A^2 + ... + A^B = {S}");
                        }
                    }
                }
                catch (OverflowException)
                {
                    MessageBox.Show("Kết quả quá lớn, vượt giới hạn kiểu long!", "Tràn số");
                }
            }
        }

        // Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtKetQua.Clear();
            cboChucNang.SelectedIndex = -1;
        }

        // Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); // chỉ đóng form Lab01Bai06, không tắt toàn chương trình
        }
    }
}
