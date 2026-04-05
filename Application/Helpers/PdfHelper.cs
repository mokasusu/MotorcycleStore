using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Quan_ly_ban_xe_may_2025.Application.Helpers
{
    public static class PdfHelper
    {
            public static void ExportHDNToPdf(
                Quan_ly_ban_xe_may_2025.Domain.Entities.HDN hdn,
                List<Quan_ly_ban_xe_may_2025.Domain.Entities.ChiTietHDN> chiTietList,
                string tenNV,
                string tenNCC)
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "PDF Files|*.pdf";
                    saveFileDialog.Title = "Lưu hóa đơn nhập";
                    saveFileDialog.FileName = $"HoaDonNhap_{hdn.MaHDN}.pdf";
                    if (saveFileDialog.ShowDialog() != DialogResult.OK)
                        return;
                    try
                    {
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
                        Paragraph title = new Paragraph("HÓA ĐƠN NHẬP HÀNG", fontTitle) { Alignment = Element.ALIGN_CENTER };
                        doc.Add(title);
                        doc.Add(new Chunk("\n"));

                        // Thông tin hóa đơn nhập
                        doc.Add(new Paragraph($"Mã hóa đơn: {hdn.MaHDN}", fontNormal));
                        doc.Add(new Paragraph($"Ngày nhập: {hdn.NgayNhap:dd/MM/yyyy}", fontNormal));
                        doc.Add(new Paragraph($"Nhân viên: {tenNV}", fontNormal));
                        doc.Add(new Paragraph($"Nhà cung cấp: {tenNCC}", fontNormal));
                        doc.Add(new Paragraph($"Tổng tiền: {hdn.TongTien:N0} VND", fontNormal));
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
                        foreach (var ct in chiTietList)
                        {
                            table.AddCell(new Phrase(stt.ToString(), fontNormal));
                            table.AddCell(new Phrase(ct.MaHang, fontNormal));
                            table.AddCell(new Phrase($"{ct.DonGia:N0}", fontNormal));
                            table.AddCell(new Phrase(ct.SoLuong.ToString(), fontNormal));
                            table.AddCell(new Phrase($"{ct.ThanhTien:N0}", fontNormal));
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
        public static void ExportHoaDonBanToPdf(
            Quan_ly_ban_xe_may_2025.Domain.Entities.HDB hdb,
            List<Quan_ly_ban_xe_may_2025.Domain.Entities.ChiTietHDB> chiTietList,
            string tenNV,
            string tenKhach)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Lưu hóa đơn";
                saveFileDialog.FileName = $"HoaDon_{hdb.MaDDH}.pdf";
                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;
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
                    Paragraph storeName = new Paragraph("Cửa Hàng HAIDON", fontStoreName) { Alignment = Element.ALIGN_CENTER };
                    doc.Add(storeName);
                    Paragraph title = new Paragraph("HÓA ĐƠN BÁN HÀNG", fontTitle) { Alignment = Element.ALIGN_CENTER };
                    doc.Add(title);
                    doc.Add(new Chunk("\n"));
                    doc.Add(new Paragraph($"Mã hóa đơn: {hdb.MaDDH}", fontNormal));
                    doc.Add(new Paragraph($"Ngày bán: {hdb.NgayMua:dd/MM/yyyy}", fontNormal));
                    doc.Add(new Paragraph($"Khách hàng: {tenKhach}", fontNormal));
                    doc.Add(new Paragraph($"Nhân viên: {tenNV}", fontNormal));
                    doc.Add(new Chunk("\n"));
                    PdfPTable table = new PdfPTable(6) { WidthPercentage = 100 };
                    table.SetWidths(new float[] { 1.5f, 3f, 2f, 2f, 2f, 2f });
                    string[] headers = { "STT", "Mã hàng", "Đơn giá", "Số lượng", "Giảm giá", "Thành tiền" };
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
                    foreach (var ct in chiTietList)
                    {
                        table.AddCell(new Phrase(stt.ToString(), fontNormal));
                        table.AddCell(new Phrase(ct.MaHang, fontNormal));
                        table.AddCell(new Phrase($"{ct.DonGiaBan:N0}", fontNormal));
                        table.AddCell(new Phrase(ct.SoLuong.ToString(), fontNormal));
                        table.AddCell(new Phrase($"{ct.GiamGia:N0}", fontNormal));
                        table.AddCell(new Phrase($"{ct.ThanhTien:N0}", fontNormal));
                        stt++;
                    }
                    // Thue & TongTien
                    table.AddCell(""); table.AddCell(""); table.AddCell(""); table.AddCell("");
                    table.AddCell(new Phrase("Thuế", fontHeader));
                    table.AddCell(new Phrase($"{hdb.Thue:P0}", fontHeader));
                    table.AddCell(""); table.AddCell(""); table.AddCell(""); table.AddCell("");
                    table.AddCell(new Phrase("Tổng tiền", fontHeader));
                    table.AddCell(new Phrase($"{hdb.TongTien:N0} VND", fontHeader));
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
         public static void ExportNhanVienToPdf(List<Quan_ly_ban_xe_may_2025.Domain.Entities.NhanVien> dsNV, string tenNguoiXuat)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Lưu danh sách nhân viên";
                saveFileDialog.FileName = $"DanhSachNhanVien.pdf";
                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;
                try
                {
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
                    Paragraph title = new Paragraph("DANH SÁCH NHÂN VIÊN", fontTitle) { Alignment = Element.ALIGN_CENTER };
                    doc.Add(title);
                    doc.Add(new Chunk("\n"));

                    doc.Add(new Paragraph($"Người xuất: {tenNguoiXuat}", fontNormal));
                    doc.Add(new Paragraph($"Ngày xuất: {DateTime.Now:dd/MM/yyyy}", fontNormal));
                    doc.Add(new Chunk("\n"));

                    // Bảng danh sách nhân viên
                    PdfPTable table = new PdfPTable(7);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 1.2f, 2.5f, 2.5f, 2.5f, 2.5f, 2.5f, 2.5f });
                    string[] headers = { "STT", "Mã NV", "Tên NV", "Giới tính", "Ngày sinh", "SĐT", "Địa chỉ" };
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
                    foreach (var nv in dsNV)
                    {
                        table.AddCell(new Phrase(stt.ToString(), fontNormal));
                        table.AddCell(new Phrase(nv.MaNV, fontNormal));
                        table.AddCell(new Phrase(nv.TenNV, fontNormal));
                        table.AddCell(new Phrase(nv.GioiTinh, fontNormal));
                        table.AddCell(new Phrase(nv.NgaySinh.ToString("dd/MM/yyyy"), fontNormal));
                        table.AddCell(new Phrase(nv.SDT, fontNormal));
                        table.AddCell(new Phrase(nv.DiaChi, fontNormal));
                        stt++;
                    }
                    doc.Add(table);
                    doc.Close();
                    MessageBox.Show("Xuất danh sách nhân viên ra PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}