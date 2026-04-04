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
        public static void ExportHDBToPdf(DataGridViewRow dgvRow, DataTable chiTietHDB, string tenNV, string tenKhach)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Lưu hóa đơn";
                saveFileDialog.FileName = $"HoaDon_{dgvRow.Cells[0].Value}.pdf";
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
                    PdfPTable table = new PdfPTable(5) { WidthPercentage = 100 };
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
                    table.AddCell(""); table.AddCell(""); table.AddCell("");
                    table.AddCell(new Phrase("Thuế", fontHeader));
                    table.AddCell(new Phrase($"{thue:P0}", fontHeader));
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
    }
}