using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Quan_ly_ban_xe_may_2025.Application.Helpers
{
    public static class ImageHelper
    {
        public static void ShowImageByMaHang(PictureBox pictureBox, string maHang, string folderName = "ProductImages")
        {
            string folderPath = Path.Combine(System.Windows.Forms.Application.StartupPath, folderName);
            string[] extensions = { ".jpg", ".jpeg", ".png" };
            foreach (var ext in extensions)
            {
                string imagePath = Path.Combine(folderPath, maHang + ext);
                if (File.Exists(imagePath))
                {
                    try
                    {
                        using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                        {
                            Image img = Image.FromStream(fs);
                            pictureBox.Image = new Bitmap(img);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi ảnh: " + ex.Message);
                    }
                    return;
                }
            }
            pictureBox.Image = null;
        }

        public static string ChonAnh(PictureBox pictureBoxName)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                string imagePath = null;
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBoxName.Image = Image.FromFile(ofd.FileName);
                    imagePath = ofd.FileName;
                }
                return imagePath;
            }
        }

        public static bool SaveImage(string imagePath, string maHang)
        {
            try
            {
                if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
                {
                    MessageBox.Show("Ảnh không hợp lệ hoặc không tồn tại.");
                    return false;
                }
                if (string.IsNullOrWhiteSpace(maHang))
                {
                    MessageBox.Show("Mã hàng không được để trống.");
                    return false;
                }
                string projectRootPath = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).FullName;
                string folderPath = Path.Combine(projectRootPath, "ProductImages");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
                string extension = Path.GetExtension(imagePath);
                string savePath = Path.Combine(folderPath, maHang + extension);
                File.Copy(imagePath, savePath, true);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message);
                return false;
            }
        }
    }
}