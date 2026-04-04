using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Views;
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Views.UsThongke;

namespace Quan_ly_ban_xe_may_2025
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            customizeDesing();
            btnTrangChu_Click(sender, e);
        }
        //Ẩn các danh mục con
        private void customizeDesing()
        {
            panelSideDanhmuc.Visible = false;
            panelSideGiaodich.Visible = false;
            panelSideHethong.Visible = false;
        }
        //Ẩn danh mục con
        private void hideSubMenu()
        {
            if (panelSideDanhmuc.Visible == true)
                panelSideDanhmuc.Visible = false;
            if (panelSideGiaodich.Visible == true)
                panelSideGiaodich.Visible = false;
            if (panelSideHethong.Visible == true)
                panelSideHethong.Visible = false;
        }
        //Hiện danh mục con
        private void showSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                hideSubMenu();
                subMenu.Visible = true;
            }
            else
                subMenu.Visible = false;
        }
        //Đánh dấu button menu
        private Button btnMenu = null;
        private Button btnSubMenu = null;
        private Color colorBtnMenu = Color.FromArgb(57, 57, 57);////Màu mặc định của button cha
        private Color colorBtnSubMenu = Color.Gray;////Màu mặc định của button con
        private Color colorBtnChange = Color.FromArgb(196, 46, 69);//Màu thay đổi khi click

        private void activateButton(Button clickedButton, Button parent = null)
        {
            // Nếu click vào button cha
            if (parent == null)
            {
                // Reset màu button cha cũ nếu khác
                if (btnMenu != null && btnMenu != clickedButton)
                {
                    btnMenu.BackColor = colorBtnMenu;
                }
                // Reset luôn màu button con nếu có
                if (btnSubMenu != null)
                {
                    btnSubMenu.BackColor = colorBtnSubMenu;
                    btnSubMenu = null; // Xóa tham chiếu button con
                }

                // Đổi màu button cha mới
                clickedButton.BackColor = Color.FromArgb(196, 46, 69);
                btnMenu = clickedButton; // Gán button cha mới
            }
            else // Nếu click vào button con
            {
                // Reset màu button con cũ nếu khác
                if (btnSubMenu != null && btnSubMenu != clickedButton)
                {
                    btnSubMenu.BackColor = colorBtnSubMenu;
                }
                // Reset màu button cha cũ nếu khác cha hiện tại
                if (btnMenu != null && btnMenu != parent)
                {
                    btnMenu.BackColor = colorBtnMenu;
                }

                // Đổi màu button con
                clickedButton.BackColor = Color.FromArgb(196, 46, 69);
                btnSubMenu = clickedButton;

                // Đổi màu button cha
                parent.BackColor = Color.FromArgb(196, 46, 69);
                btnMenu = parent;
            }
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

            // Thêm UserControl mới vào panelMain
            panelMain.Controls.Clear();  // Xóa tất cả các control cũ
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);  // Thêm UserControl mới vào panel
        }
        private void btnDanhmuc_Click(object sender, EventArgs e)
        {
            activateButton(btnDanhmuc);
            showSubMenu(panelSideDanhmuc);
        }
        private void btnGiaodich_Click(object sender, EventArgs e)
        {
            activateButton(btnGiaodich);
            showSubMenu(panelSideGiaodich);
        }
        private void btnBaocao_Click(object sender, EventArgs e)
        {
            hideSubMenu();
            LoadControl(new UsThongke());
            activateButton(btnBaocao);
        }
        private void btnHethong_Click(object sender, EventArgs e)
        {
            activateButton(btnHethong);
            showSubMenu(panelSideHethong);
        }
        private void btnKhachhang_Click_1(object sender, EventArgs e)
        {
            LoadControl(new UsKhachHang());
            activateButton(btnKhachhang, btnDanhmuc);
        }
        private void btnNhanvien_Click(object sender, EventArgs e)
        {
            LoadControl(new UsNhanVien());
            activateButton(btnNhanvien, btnDanhmuc);
        }

        private void btnDMHang_Click(object sender, EventArgs e)
        {
            LoadControl(new UsHang());
            activateButton(btnDMHang, btnDanhmuc);
        }
        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            hideSubMenu();
            LoadControl(new UsTrangChu());
            activateButton(btnTrangChu);
        }
        private void btnNCC_Click(object sender, EventArgs e)
        {
            LoadControl(new UsNcc());
            activateButton(btnNCC, btnDanhmuc);
        }

        private void btnBanhang_Click(object sender, EventArgs e)
        {
            LoadControl(new UsBanHang());
            activateButton(btnBanhang, btnGiaodich);
        }

        private void btnNhaphang_Click(object sender, EventArgs e)
        {
            LoadControl(new UsNhapHang());
            activateButton(btnNhaphang, btnGiaodich);
        }

        private void btnHDB_Click(object sender, EventArgs e)
        {
            LoadControl(new UsHDB());
            activateButton(btnHDB, btnDanhmuc);
        }

        private void btnHDN_Click(object sender, EventArgs e)
        {
            LoadControl(new UsHDN());
            activateButton(btnHDN, btnDanhmuc);
        }

        private void btnDoimatkhau_Click(object sender, EventArgs e)
        {
            LoadControl(new UsThongTin());
            activateButton(btnThongTin, btnHethong);
        }

        private void btnDangxuat_Click(object sender, EventArgs e)
        {
            Form fLogin = new frmLogin();
            this.Hide();
            fLogin.ShowDialog();
            fLogin.Show();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }       
    }
}
