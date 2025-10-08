using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Lab01Bai09 : Form
    {
        private List<string> danhSachMonAn;
        private Random random = new Random();

        public Lab01Bai09()
        {
            InitializeComponent();
            this.Load += Lab01Bai09_Load;
        }

        private void Lab01Bai09_Load(object sender, EventArgs e)
        {
            // Danh sách mặc định
            danhSachMonAn = new List<string>
            {
                "Bún riêu",
                "Bún thịt nướng",
                "Cơm tấm sườn trứng",
                "Phở",
                "Gỏi cuốn"
            };

            CapNhatListBox();
            txtKetQua.ReadOnly = true;
        }

        private void CapNhatListBox()
        {
            lstMonAn.Items.Clear();
            foreach (string mon in danhSachMonAn)
            {
                lstMonAn.Items.Add(mon);
            }
        }

        // Nút Thêm món ăn
        private void btnThem_Click(object sender, EventArgs e)
        {
            string monMoi = txtMonAn.Text.Trim();

            if (string.IsNullOrWhiteSpace(monMoi))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn!", "Thông báo");
                return;
            }

            if (!danhSachMonAn.Contains(monMoi, StringComparer.OrdinalIgnoreCase))
            {
                danhSachMonAn.Add(monMoi);
                CapNhatListBox();
                txtMonAn.Clear();
            }
            else
            {
                MessageBox.Show("Món ăn đã có trong danh sách!", "Thông báo");
            }
        }

        // Nút Tìm món ăn (Random)
        private void btnTimMonAn_Click(object sender, EventArgs e)
        {
            if (danhSachMonAn.Count == 0)
            {
                MessageBox.Show("Danh sách món ăn đang trống!", "Thông báo");
                return;
            }

            int index = random.Next(danhSachMonAn.Count);
            string monHomNay = danhSachMonAn[index];
            txtKetQua.Text = monHomNay;
        }

        // Nút Xóa món được chọn
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lstMonAn.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo");
                return;
            }

            string monXoa = lstMonAn.SelectedItem.ToString();
            danhSachMonAn.Remove(monXoa);
            CapNhatListBox();
        }

        // Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
