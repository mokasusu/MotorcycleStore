using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using OfficeOpenXml;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Functions
{
    internal class SqlFunctions
    {
        public static DataTable GetDataToTable(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection conn = new DBConnection().Connect();
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                adapter.Fill(dt);
            }
            finally
            {
                DBConnection.Disconnect();
            }
            return dt;
        }

        public void LoadDataGridView(DataTable dt, DataGridView dataGridViewName, string select)
        {
            try
            {
                dt = GetDataToTable(select);
                dataGridViewName.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu lên DataGridView: " + ex.Message);
            }
        }

        public void loadComboBox(DataTable dt, ComboBox comboBoxName, string select, String value, String display)
        {
            try
            {
                dt = GetDataToTable(select);
                // Thêm một dòng mặc định vào đầu DataTable (dòng không có giá trị)
                DataRow newRow = dt.NewRow();
                newRow[value] = DBNull.Value;  // Gán giá trị DBNull cho cột id
                newRow[display] = "None"; // Gán giá trị rỗng cho cột name
                dt.Rows.InsertAt(newRow, 0); // Thêm dòng vào đầu DataTable
                comboBoxName.DataSource = dt;
                comboBoxName.ValueMember = value;
                comboBoxName.DisplayMember = display;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu lên DataGridView: " + ex.Message);
            }
        }
        //Hàm thực thi câu lệnh SQL
        public int QueryDatabase(string sql)
        {
            int rowEffect = 0;
            using (SqlConnection conn = new DBConnection().Connect())
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    rowEffect = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi truy vấn: " + ex.Message, "Lỗi SQL");
                }
            }
            return rowEffect;
        }
        //Hàm thực thi câu lệnh select
        public object SelectDatabase(string select)
        {
            object result = null;
            try
            {
                SqlConnection conn = new DBConnection().Connect();
                SqlCommand cmd = new SqlCommand(select, conn);
                result = cmd.ExecuteScalar();
            }
            finally
            {
                DBConnection.Disconnect();
            }
            return result;
        }

        public string IdTuTang(string query, string idName)
        {
            string id = idName;
            try
            {
                SqlConnection conn = new DBConnection().Connect();
                SqlCommand cmd = new SqlCommand(query, conn);
                object result = cmd.ExecuteScalar();
                int soId = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) + 1 : 1;

                if (soId < 10)
                {
                    id += "0";
                }
                id += soId.ToString();
            }
            finally
            {
                DBConnection.Disconnect();
            }
            return id;
        }

        //Hàm tạo mã hóa đơn bán theo cấu trúc DHyyMMddXXX
        public static string TaoMaHDB()
        {
            string DH = "B";
            string ngayThangNam = DateTime.Now.ToString("yyMMdd");
            string maGoc = DH + ngayThangNam;
            //Kiểm tra kêt nối CSDL
            if (DBConnection.connection == null || DBConnection.connection.State == ConnectionState.Closed)
            {
                new DBConnection().Connect();
            }

            // Lấy số thứ tự lớn nhất trong ngày hiện tại
            string query = $"SELECT MAX(MaHDB) FROM tblHoaDonBan WHERE MaHDB LIKE '{maGoc}%'";
            SqlCommand cmd = new SqlCommand(query, DBConnection.connection);
            object result = cmd.ExecuteScalar();

            int soThuTu = 1; // Nếu chưa có đơn nào hôm nay

            if (result != null && result != DBNull.Value)
            {
                string maCuoi = result.ToString();
                string soCuoi = maCuoi.Substring(maCuoi.Length - 3);
                int.TryParse(soCuoi, out soThuTu);
                soThuTu += 1;
            }

            string maMoi = maGoc + soThuTu.ToString("D3");
            return maMoi;
        }
        //Hàm tạo mã hóa đơn nhập theo cấu trúc DHyyMMddXXX
        public static string TaoMaHDN()
        {
            string DN = "N";
            string ngayThangNam = DateTime.Now.ToString("yyMMdd");
            string maGoc = DN + ngayThangNam;

            //Kiểm tra kêt nối CSDL
            if (DBConnection.connection == null || DBConnection.connection.State == ConnectionState.Closed)
            {
                new DBConnection().Connect();
            }

            // Lấy số thứ tự lớn nhất trong ngày hiện tại
            string query = $"SELECT MAX(MaHDN) FROM tblHoaDonNhap WHERE MaHDN LIKE '{maGoc}%'";
            SqlCommand cmd = new SqlCommand(query, DBConnection.connection);
            object result = cmd.ExecuteScalar();

            int soThuTu = 1; // Nếu chưa có đơn nào hôm nay

            if (result != null && result != DBNull.Value)
            {
                string maCuoi = result.ToString();
                string soCuoi = maCuoi.Substring(maCuoi.Length - 3);
                int.TryParse(soCuoi, out soThuTu);
                soThuTu += 1;
            }

            string maMoi = maGoc + soThuTu.ToString("D3");
            return maMoi;
        }
        // hàm xuất excel 
        public static void ExportDataTableToExcel(DataTable dataTable, string sheetName = "Sheet1")
        {
            // Thiết lập EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Chọn nơi lưu file Excel";
                saveFileDialog.FileName = "export.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add(sheetName);

                        // Header
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            worksheet.Cells[1, i + 1].Value = dataTable.Columns[i].ColumnName;
                            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                        }

                        // Dữ liệu
                        for (int row = 0; row < dataTable.Rows.Count; row++)
                        {
                            for (int col = 0; col < dataTable.Columns.Count; col++)
                            {
                                worksheet.Cells[row + 2, col + 1].Value = dataTable.Rows[row][col];
                            }
                        }

                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Lưu file
                        FileInfo fileInfo = new FileInfo(saveFileDialog.FileName);
                        package.SaveAs(fileInfo);

                        MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
        public static void ExportMultipleTablesToExcel(Dictionary<string, DataTable> tables)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Chọn nơi lưu file Excel";
                saveFileDialog.FileName = "export.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage package = new ExcelPackage())
                    {
                        foreach (var entry in tables)
                        {
                            string sheetName = entry.Key;
                            DataTable dataTable = entry.Value;

                            var worksheet = package.Workbook.Worksheets.Add(sheetName);

                            // Header
                            for (int i = 0; i < dataTable.Columns.Count; i++)
                            {
                                worksheet.Cells[1, i + 1].Value = dataTable.Columns[i].ColumnName;
                                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                            }

                            // Dữ liệu
                            for (int row = 0; row < dataTable.Rows.Count; row++)
                            {
                                for (int col = 0; col < dataTable.Columns.Count; col++)
                                {
                                    var value = dataTable.Rows[row][col];
                                    var cell = worksheet.Cells[row + 2, col + 1];
                                    cell.Value = value;

                                    // Nếu là DateTime thì định dạng lại
                                    if (value is DateTime)
                                    {
                                        cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                    }
                                }
                            }

                            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                        }

                        FileInfo fileInfo = new FileInfo(saveFileDialog.FileName);
                        package.SaveAs(fileInfo);

                        MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
        public static void HienThiAnhTheoMaHang(PictureBox pictureBox, string maHang, string folderName = "ProductImages")
        {
            string folderPath = Path.Combine(System.Windows.Forms.Application.StartupPath, folderName);
            string[] extensions = { ".jpg", ".jpeg", ".png" };

            foreach (var ext in extensions)
            {
                string imagePath = Path.Combine(folderPath, maHang + ext);
                Console.WriteLine("Đang kiểm tra ảnh tại: " + imagePath);

                if (File.Exists(imagePath))
                {
                    try
                    {
                        using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                        {
                            System.Drawing.Image img = System.Drawing.Image.FromStream(fs);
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
        // chọn ảnh rồi hiển thị lên picturebox
        public static String ChonAnh(PictureBox pictureBoxName)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                String imagePath = null;
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Hiển thị ảnh
                    pictureBoxName.Image = System.Drawing.Image.FromFile(ofd.FileName);

                    // Ghi nhớ đường dẫn ảnh được chọn
                    imagePath = ofd.FileName;
                }
                return imagePath;
            }
        }
        // lưu tên ảnh theo mã hàng vào file ProductImages
        public static bool LuuAnh(string imagePath, string maHang)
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

                // Lấy đường dẫn gốc của project 
                string projectRootPath = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).FullName;

                // Tạo đường dẫn thư mục ProductImages (nếu chưa có thì tạo)
                string folderPath = Path.Combine(projectRootPath, "ProductImages");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // Lấy phần mở rộng của file ảnh (ví dụ: .jpg, .png)
                string extension = Path.GetExtension(imagePath);
                string savePath = Path.Combine(folderPath, maHang + extension);

                // Sao chép ảnh vào thư mục đích, ghi đè nếu có
                File.Copy(imagePath, savePath, true);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message);
                return false;
            }
        }

        public static void XuatPDFHoaDonBan(DataGridViewRow dgvRow, DataTable chiTietHDB, string tenNV, string tenKhach)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Lưu hóa đơn";
                saveFileDialog.FileName = $"HoaDon_{dgvRow.Cells[0].Value}.pdf";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                    iTextSharp.text.Font fontTitle = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font fontStoreName = new iTextSharp.text.Font(bf, 14, iTextSharp.text.Font.ITALIC);
                    iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.NORMAL);
                    iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);

                    Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
                    PdfWriter.GetInstance(doc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    doc.Open();

                    // Tên cửa hàng
                    Paragraph storeName = new Paragraph("Cửa Hàng HAIDON", fontStoreName) { Alignment = Element.ALIGN_CENTER };
                    doc.Add(storeName);

                    // Tiêu đề
                    Paragraph title = new Paragraph("HÓA ĐƠN BÁN HÀNG", fontTitle) { Alignment = Element.ALIGN_CENTER };
                    doc.Add(title);
                    doc.Add(new Chunk("\n"));

                    // Thông tin hóa đơn
                    doc.Add(new Paragraph($"Mã hóa đơn: {dgvRow.Cells[0].Value}", fontNormal));

                    DateTime ngayBan = DateTime.MinValue;
                    if (DateTime.TryParse(dgvRow.Cells[5].Value?.ToString(), out ngayBan))
                        doc.Add(new Paragraph($"Ngày bán: {ngayBan:dd/MM/yyyy}", fontNormal));
                    else
                        doc.Add(new Paragraph($"Ngày bán: ", fontNormal));

                    doc.Add(new Paragraph($"Khách hàng: {tenKhach}", fontNormal));
                    doc.Add(new Paragraph($"Nhân viên: {tenNV}", fontNormal));
                    doc.Add(new Chunk("\n"));

                    decimal thue = 0m, tongTien = 0m;
                    decimal.TryParse(dgvRow.Cells[6].Value?.ToString(), out thue);
                    decimal.TryParse(dgvRow.Cells[7].Value?.ToString(), out tongTien);

                    // Bảng chi tiết
                    PdfPTable table = new PdfPTable(5)
                    {
                        WidthPercentage = 100
                    };
                    table.SetWidths(new float[] { 1.5f, 3f, 2f, 2f, 2f });

                    string[] headers = { "STT", "Mã hàng", "Đơn giá", "Giảm giá", "Thành tiền" };
                    foreach (string header in headers)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header, fontHeader))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                        table.AddCell(cell);
                    }

                    int stt = 1;
                    foreach (DataRow row in chiTietHDB.Rows)
                    {
                        decimal donGia = Convert.ToDecimal(row["DonGiaBan"]);
                        decimal giamGia = Convert.ToDecimal(row["GiamGia"]);
                        decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);

                        table.AddCell(new Phrase(stt.ToString(), fontNormal));
                        table.AddCell(new Phrase(row["MaHang"].ToString(), fontNormal));
                        table.AddCell(new Phrase($"{donGia:N0}", fontNormal));
                        table.AddCell(new Phrase($"{giamGia:N0}", fontNormal));
                        table.AddCell(new Phrase($"{thanhTien:N0}", fontNormal));
                        stt++;
                    }

                    // Dòng Thuế
                    table.AddCell(""); table.AddCell(""); table.AddCell("");
                    table.AddCell(new Phrase("Thuế", fontHeader));
                    table.AddCell(new Phrase($"{thue:P0}", fontHeader));

                    // Dòng Tổng tiền
                    table.AddCell(""); table.AddCell(""); table.AddCell("");
                    table.AddCell(new Phrase("Tổng tiền", fontHeader));
                    table.AddCell(new Phrase($"{tongTien:N0} VND", fontHeader));

                    doc.Add(table);
                    doc.Close();

                    MessageBox.Show("Xuất hóa đơn ra PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        public static void XuatPDFHoaDonNhap(DataRow hoaDonRow, DataTable chiTietHDN, string tenNV, string tenNCC)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Lưu hóa đơn nhập";
                saveFileDialog.FileName = $"HoaDonNhap_{hoaDonRow["MaHDN"]}.pdf";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return; // Người dùng hủy

                try
                {
                    // Font Unicode chuẩn
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    iTextSharp.text.Font fontTitle = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.NORMAL);
                    iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font fontStoreName = new iTextSharp.text.Font(bf, 14, iTextSharp.text.Font.ITALIC);

                    Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
                    PdfWriter.GetInstance(doc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    doc.Open();

                    // Tên cửa hàng
                    Paragraph storeName = new Paragraph("Cửa Hàng HAIDON", fontStoreName) { Alignment = Element.ALIGN_CENTER };
                    doc.Add(storeName);

                    // Tiêu đề
                    Paragraph title = new Paragraph("HÓA ĐƠN NHẬP HÀNG", fontTitle);
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    doc.Add(new Chunk("\n"));

                    // Thông tin hóa đơn nhập
                    doc.Add(new Paragraph($"Mã hóa đơn: {hoaDonRow["MaHDN"]}", fontNormal));
                    doc.Add(new Paragraph($"Ngày nhập: {((DateTime)hoaDonRow["NgayNhap"]).ToString("dd/MM/yyyy")}", fontNormal));
                    doc.Add(new Paragraph($"Nhân viên: {tenNV}", fontNormal)); // Tên nhân viên
                    doc.Add(new Paragraph($"Nhà cung cấp: {tenNCC}", fontNormal)); // Tên nhà cung cấp
                    decimal tongTien = Convert.ToDecimal(hoaDonRow["TongTien"]);
                    doc.Add(new Paragraph($"Tổng tiền: {tongTien:N0} VND", fontNormal));
                    doc.Add(new Chunk("\n"));

                    // Bảng chi tiết hóa đơn nhập
                    PdfPTable table = new PdfPTable(5);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 1.5f, 3f, 2f, 2f, 2f });

                    // Header bảng
                    string[] headers = { "STT", "Mã hàng", "Đơn giá", "Số lượng", "Thành tiền" };
                    foreach (string header in headers)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header, fontHeader))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                        table.AddCell(cell);
                    }

                    // Dữ liệu chi tiết
                    int stt = 1;
                    foreach (DataRow row in chiTietHDN.Rows)
                    {
                        decimal donGia = Convert.ToDecimal(row["DonGia"]);
                        int soLuong = Convert.ToInt32(row["SoLuong"]);
                        decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);

                        table.AddCell(new Phrase(stt.ToString(), fontNormal));
                        table.AddCell(new Phrase(row["MaHang"].ToString(), fontNormal));
                        table.AddCell(new Phrase($"{donGia:N0}", fontNormal));
                        table.AddCell(new Phrase(soLuong.ToString(), fontNormal));
                        table.AddCell(new Phrase($"{thanhTien:N0}", fontNormal));
                        stt++;
                    }

                    doc.Add(table);
                    doc.Close();

                    MessageBox.Show("Xuất hóa đơn nhập ra PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
