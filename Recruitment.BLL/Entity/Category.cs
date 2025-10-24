using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class Category : ModelBase
    {
        public int JOBCATEGORYID { get; set; }
        public string CATEGORY_NAME { get; set; }
        public int CATEGORY_COUNT { get; set; }
    }
}
