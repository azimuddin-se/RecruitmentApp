using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class MenuTreeItem : ModelBase
    {
        public int Id { get; set; }
        public string TextEng { get; set; }
        public string TextBan { get; set; }
        public string Url { get; set; }
        public string? ParentId { get; set; }
        public string OrderColumn { get; set; }
        public string Icon { get; set; }
        public string ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleUrl { get; set; }
        public string ChildCount { get; set; }

        public List<MenuTreeItem> Children { get; set; } = new();
    }
}
