using System;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Lab01Bai04 : Form
    {
        public Lab01Bai04()
        {
            InitializeComponent();
        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
            try
            {
                string input = txtSo.Text.Trim();

                if (!long.TryParse(input, out long number) || number < 0 || number > 999999999999)
                {
                    MessageBox.Show("Vui lòng nhập số nguyên dương có tối đa 12 chữ số!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtKetQua.Text = DocSoTiengViet(number);
            }
            catch
            {
                MessageBox.Show("Có lỗi khi xử lý!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSo.Clear();
            txtKetQua.Clear();
            txtSo.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ------------------ HÀM ĐỌC SỐ ------------------
        private string DocSoTiengViet(long number)
        {
            if (number == 0) return "Không";

            string[] dv = { "", "nghìn", "triệu", "tỷ" };
            string result = "";
            int i = 0;

            while (number > 0)
            {
                int block = (int)(number % 1000);
                number /= 1000;

                if (block > 0)
                {
                    string blockText = DocBlock(block);
                    result = blockText + " " + dv[i] + " " + result;
                }

                i++;
            }

            // Chuẩn hóa: xóa khoảng trắng dư và viết hoa chữ đầu
            result = result.Trim();
            result = char.ToUpper(result[0]) + result.Substring(1);
            return result;
        }

        private string DocBlock(int number)
        {
            string[] donvi = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

            int tram = number / 100;
            int chuc = (number % 100) / 10;
            int don = number % 10;

            string result = "";

            if (tram > 0)
            {
                result += donvi[tram] + " trăm ";
                if (chuc == 0 && don > 0)
                    result += "lẻ ";
            }

            if (chuc > 0)
            {
                if (chuc == 1)
                    result += "mười ";
                else
                    result += donvi[chuc] + " mươi ";
            }

            if (don > 0)
            {
                if (chuc > 1 && don == 1)
                    result += "mốt";
                else if (chuc >= 1 && don == 5)
                    result += "lăm";
                else
                    result += donvi[don];
            }

            return result.Trim();
        }
    }
}

