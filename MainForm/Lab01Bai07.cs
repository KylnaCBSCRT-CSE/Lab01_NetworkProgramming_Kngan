using System;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Lab01Bai07 : Form
    {
        public Lab01Bai07()
        {
            InitializeComponent();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            txtKetQua.Clear();

            // Kiểm tra nhập hợp lệ
            if (!int.TryParse(txtNgay.Text, out int ngay) ||
                !int.TryParse(txtThang.Text, out int thang) ||
                !int.TryParse(txtNam.Text, out int nam))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số cho ngày, tháng, năm!", "Lỗi nhập liệu");
                return;
            }

            // Kiểm tra ngày tháng hợp lệ sơ bộ
            if (ngay < 1 || ngay > 31 || thang < 1 || thang > 12)
            {
                MessageBox.Show("Ngày hoặc tháng không hợp lệ!", "Lỗi");
                return;
            }

            string cung = XacDinhCungHoangDao(ngay, thang);

            txtKetQua.AppendText($"Ngày sinh: {ngay}/{thang}/{nam}\r\n");
            txtKetQua.AppendText($"Cung hoàng đạo của bạn là: {cung}");
        }

        private string XacDinhCungHoangDao(int ngay, int thang)
        {
            switch (thang)
            {
                case 1:
                    return (ngay >= 21) ? "Bảo Bình" : "Ma Kết";
                case 2:
                    return (ngay >= 20) ? "Song Ngư" : "Bảo Bình";
                case 3:
                    return (ngay >= 21) ? "Bạch Dương" : "Song Ngư";
                case 4:
                    return (ngay >= 21) ? "Kim Ngưu" : "Bạch Dương";
                case 5:
                    return (ngay >= 22) ? "Song Tử" : "Kim Ngưu";
                case 6:
                    return (ngay >= 22) ? "Cự Giải" : "Song Tử";
                case 7:
                    return (ngay >= 23) ? "Sư Tử" : "Cự Giải";
                case 8:
                    return (ngay >= 23) ? "Xử Nữ" : "Sư Tử";
                case 9:
                    return (ngay >= 24) ? "Thiên Bình" : "Xử Nữ";
                case 10:
                    return (ngay >= 24) ? "Thần Nông" : "Thiên Bình";
                case 11:
                    return (ngay >= 23) ? "Nhân Mã" : "Thần Nông";
                case 12:
                    return (ngay >= 22) ? "Ma Kết" : "Nhân Mã";
                default:
                    return "Không xác định";
            }
        }
    }
}

