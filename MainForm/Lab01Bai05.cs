using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Lab01Bai05 : Form
    {
        // Dictionary lưu giá vé chuẩn
        Dictionary<string, double> giaChuan = new Dictionary<string, double>()
        {
            {"Đào, phở và piano", 45000 },
            {"Mai", 100000 },
            {"Gặp lại chị bầu", 70000 },
            {"Tarot", 90000 }
        };

        // Dictionary lưu phòng chiếu hợp lệ của từng phim
        Dictionary<string, List<int>> phongChieu = new Dictionary<string, List<int>>()
        {
            {"Đào, phở và piano", new List<int> {1, 2, 3}},
            {"Mai", new List<int> {2, 3}},
            {"Gặp lại chị bầu", new List<int> {1}},
            {"Tarot", new List<int> {3}}
        };

        // Danh sách ghế đã bán (để tránh trùng)
        List<string> gheDaBan = new List<string>();

        public Lab01Bai05()
        {
            InitializeComponent();
        }

        private void Lab01Bai05_Load(object sender, EventArgs e)
        {
            // Thêm danh sách phim
            cboPhim.Items.AddRange(giaChuan.Keys.ToArray());
            cboPhim.SelectedIndex = 0;

            // Thêm phòng
            cboPhong.Items.AddRange(new string[] { "Phòng 1", "Phòng 2", "Phòng 3" });
            cboPhong.SelectedIndex = 0;

            // Thêm danh sách ghế
            string[] hangGhe = { "A", "B", "C" };
            for (int i = 1; i <= 5; i++)
            {
                foreach (string hang in hangGhe)
                {
                    clbGhe.Items.Add($"{hang}{i}");
                }
            }
        }

        private void btnDatVe_Click(object sender, EventArgs e)
        {
            string tenKH = txtTenKH.Text.Trim();
            string phim = cboPhim.SelectedItem.ToString();
            int phong = cboPhong.SelectedIndex + 1;

            if (string.IsNullOrEmpty(tenKH))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!");
                return;
            }

            // Kiểm tra phòng chiếu hợp lệ
            if (!phongChieu[phim].Contains(phong))
            {
                MessageBox.Show($"Phim '{phim}' không chiếu ở phòng {phong}!", "Lỗi chọn phòng");
                return;
            }

            // Lấy danh sách ghế được chọn
            List<string> gheChon = clbGhe.CheckedItems.Cast<string>().ToList();
            if (gheChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!");
                return;
            }

            // Kiểm tra ghế đã bán
            foreach (var g in gheChon)
            {
                if (gheDaBan.Contains($"{phong}-{g}"))
                {
                    MessageBox.Show($"Ghế {g} ở phòng {phong} đã được bán!");
                    return;
                }
            }

            // Xác định giá vé chuẩn
            double giaCoBan = giaChuan[phim];
            double tongTien = 0;

            foreach (string ghe in gheChon)
            {
                double heSo = 1; // mặc định vé thường

                if (ghe == "A1" || ghe == "A5" || ghe == "C1" || ghe == "C5")
                    heSo = 0.25; // vé vớt
                else if (ghe == "B2" || ghe == "B3" || ghe == "B4")
                    heSo = 2; // vé VIP

                tongTien += giaCoBan * heSo;
                gheDaBan.Add($"{phong}-{ghe}");
            }

            // Hiển thị thông tin
            txtKetQua.Text =
                $"Khách hàng: {tenKH}\r\n" +
                $"Phim: {phim}\r\n" +
                $"Phòng chiếu: {phong}\r\n" +
                $"Ghế đã chọn: {string.Join(", ", gheChon)}\r\n" +
                $"Tổng tiền: {tongTien:N0} VNĐ";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtTenKH.Clear();
            txtKetQua.Clear();
            for (int i = 0; i < clbGhe.Items.Count; i++)
            {
                clbGhe.SetItemChecked(i, false);
            }
            cboPhim.SelectedIndex = 0;
            cboPhong.SelectedIndex = 0;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
