using System;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Lab01Bai03 : Form
    {
        public Lab01Bai03()
        {
            InitializeComponent();
        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
            try
            {
                int so = int.Parse(txtSo.Text);
                string ketQua = "";

                switch (so)
                {
                    case 0: ketQua = "Không"; break;
                    case 1: ketQua = "Một"; break;
                    case 2: ketQua = "Hai"; break;
                    case 3: ketQua = "Ba"; break;
                    case 4: ketQua = "Bốn"; break;
                    case 5: ketQua = "Năm"; break;
                    case 6: ketQua = "Sáu"; break;
                    case 7: ketQua = "Bảy"; break;
                    case 8: ketQua = "Tám"; break;
                    case 9: ketQua = "Chín"; break;
                    default:
                        MessageBox.Show("Vui lòng nhập số nguyên từ 0 đến 9!",
                            "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                txtKetQua.Text = ketQua;
            }
            catch
            {
                MessageBox.Show("Giá trị nhập không hợp lệ. Hãy nhập một số nguyên!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        private void button3_Click(object sender, EventArgs e)
        {
           
        }
    }
}
