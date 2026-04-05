using System.Collections.Generic;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Application.DTOs;
public static class ComboBoxHelper
{
    public static void Bind(ComboBox cb, List<ComboBoxDTO> data)
    {
        cb.DataSource = data;
        cb.DisplayMember = "Display";
        cb.ValueMember = "Value";
    }
}