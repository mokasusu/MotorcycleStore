using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class ComboBoxItem
    {
        public string Value { get; set; }// giá trị thực tế của item
        public string Display { get; set; }// giá trị hiển thị của item

        public override string ToString() => Display; //Hiển thị trên ComboBox
    }
}
