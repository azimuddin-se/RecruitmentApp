using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class District
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int DivisionId { get; set; }
    }
}
