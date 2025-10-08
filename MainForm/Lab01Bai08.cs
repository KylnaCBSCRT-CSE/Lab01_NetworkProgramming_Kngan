using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Lab01Bai08 : Form
    {
        public Lab01Bai08()
        {
            InitializeComponent();
            txtKetQua.Multiline = true;
            txtKetQua.ReadOnly = true;
        }

        private void btnXuLy_Click(object sender, EventArgs e)
        {
            txtKetQua.Clear();

            string input = txtInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Vui lòng nhập dữ liệu!", "Lỗi nhập liệu");
                return;
            }

            // Tách các phần tử theo dấu phẩy
            string[] parts = input.Split(',');
            if (parts.Length < 2)
            {
                MessageBox.Show("Sai định dạng! Phải có tên và ít nhất 1 điểm.", "Lỗi format");
                return;
            }

            string hoTen = parts[0].Trim();
            List<double> dsDiem = new List<double>();

            bool hopLe = true;
            for (int i = 1; i < parts.Length; i++)
            {
                if (double.TryParse(parts[i].Trim(), out double diem))
                {
                    if (diem < 0 || diem > 10)
                    {
                        hopLe = false;
                        break;
                    }
                    dsDiem.Add(diem);
                }
                else
                {
                    hopLe = false;
                    break;
                }
            }

            if (!hopLe || dsDiem.Count == 0)
            {
                MessageBox.Show("Sai format điểm! Vui lòng nhập đúng dạng: Tên, điểm1, điểm2, ...", "Lỗi format");
                return;
            }

            // ✅ Hiển thị thông tin
            txtKetQua.AppendText("Đã nhập đúng format!\r\n\r\n");
            txtKetQua.AppendText($"Họ và tên: {hoTen}\r\n\r\n");

            // Danh sách điểm
            for (int i = 0; i < dsDiem.Count; i++)
            {
                txtKetQua.AppendText($"Môn {i + 1}: {dsDiem[i]}\r\n");
            }

            // Tính điểm trung bình
            double dtb = dsDiem.Average();

            // Tìm điểm cao nhất, thấp nhất
            double max = dsDiem.Max();
            double min = dsDiem.Min();

            // Số môn đậu (>=5), rớt (<5)
            int soMonDau = dsDiem.Count(d => d >= 5);
            int soMonRot = dsDiem.Count(d => d < 5);

            // Xếp loại
            string xepLoai = XepLoai(dtb, dsDiem);

            txtKetQua.AppendText("\r\n---------------------------------\r\n");
            txtKetQua.AppendText($"Điểm trung bình: {dtb:F2}\r\n");
            txtKetQua.AppendText($"Điểm cao nhất: {max}\r\n");
            txtKetQua.AppendText($"Điểm thấp nhất: {min}\r\n");
            txtKetQua.AppendText($"Số môn đậu: {soMonDau}\r\n");
            txtKetQua.AppendText($"Số môn rớt: {soMonRot}\r\n");
            txtKetQua.AppendText($"Xếp loại: {xepLoai}\r\n");
        }

        private string XepLoai(double dtb, List<double> dsDiem)
        {
            if (dtb >= 8 && dsDiem.All(d => d >= 6.5))
                return "Giỏi";
            else if (dtb >= 6.5 && dsDiem.All(d => d >= 5))
                return "Khá";
            else if (dtb >= 5 && dsDiem.All(d => d >= 3.5))
                return "Trung bình";
            else if (dtb >= 3.5 && dsDiem.All(d => d >= 2))
                return "Yếu";
            else
                return "Kém";
        }
    }
}

