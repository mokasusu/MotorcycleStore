using System.Windows.Forms;

namespace Quan_ly_ban_xe_may_2025.Application.Helpers
{
	public static class ValidHelper
	{
		// Kiểm tra số điện thoại hợp lệ (10 số, bắt đầu bằng 0)
		public static bool IsValidPhone(string sdt)
		{
			return !string.IsNullOrWhiteSpace(sdt) && sdt.Length == 10 && sdt[0] == '0' && sdt.All(char.IsDigit);
		}

		// Kiểm tra TextBox không rỗng
		public static bool IsNotEmpty(TextBox txt)
		{
			return !string.IsNullOrWhiteSpace(txt.Text);
		}

		// Kiểm tra ComboBox đã chọn mục hợp lệ (không phải index 0)
		public static bool IsComboBoxSelected(ComboBox cmb)
		{
			return cmb.SelectedIndex > 0;
		}
	}
}
