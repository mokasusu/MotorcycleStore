using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
// ...existing code...
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Quan_ly_ban_xe_may_2025.Application.Services;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongke : UserControl
    {
        public UsThongke()
        {
            InitializeComponent();
        }

        private Color defaultColor = SystemColors.Control;
        private Color clickedColor = SystemColors.ButtonShadow;
        private Button buttonTruoc = null;
        public void doiMauButton()
        {

        }
        private void LoadControl(UserControl uc)
        {
            // Kiểm tra nếu panelMain có control nào
            if (panelMain.Controls.Count > 0)
            {
                // Giải phóng tài nguyên của UserControl hiện tại
                UserControl currentControl = panelMain.Controls[0] as UserControl;
                if (currentControl != null)
                {
                    currentControl.Dispose();  // Giải phóng tài nguyên của UserControl cũ
                }
            }
            panelMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
            DataTable dt = new DataTable();
        }


        
        private readonly ThongKeService _thongKeService = new ThongKeService();
        private void UsThongke_Load(object sender, EventArgs e)
        {
            buttonTruoc = btnThongKeDoanhThu;
            LoadControl(new UsThongKeDoanhThu());
            lbSanPham.Text = _thongKeService.GetSoLuongSanPham().ToString();
            lbNhanVien.Text = _thongKeService.GetSoLuongNhanVien().ToString();
            lbKhachHang.Text = _thongKeService.GetSoLuongKhachHang().ToString();
            lbNhaCungCap.Text = _thongKeService.GetSoLuongNhaCungCap().ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadControl(new UsThongKeDoanhThu());
            btnThongKeDoanhThu.BackColor = clickedColor;
            buttonTruoc.BackColor = defaultColor;
            buttonTruoc = btnThongKeDoanhThu;
        }

        private void btnThongKeChiPhi_Click(object sender, EventArgs e)
        {
            LoadControl(new UsThongKeChiPhi());
            btnThongKeChiPhi.BackColor = clickedColor;
            buttonTruoc.BackColor = defaultColor;
            buttonTruoc = btnThongKeChiPhi;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            LoadControl(new UsThongKeSanPham());
            btnThongKeSanPham.BackColor = clickedColor;
            buttonTruoc.BackColor = defaultColor;
            buttonTruoc = btnThongKeSanPham;
        }
        private void btnThongKeNhanVien_Click(object sender, EventArgs e)
        {
            LoadControl(new UsThongKeNhanVien());
            btnThongKeNhanVien.BackColor = clickedColor;
            buttonTruoc.BackColor = defaultColor;
            buttonTruoc = btnThongKeNhanVien;
        }

        private void btnThongKeHoaDon_Click(object sender, EventArgs e)
        {
            LoadControl(new UsThongKeHoaDon());
            btnThongKeHoaDon.BackColor = clickedColor;
            buttonTruoc.BackColor = defaultColor;
            buttonTruoc = btnThongKeHoaDon;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
