using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class LocationCV : ModelBase
    {
        public string ID {  get; set; }
        public string LocationName { get; set; }
        public string LocationCode { get; set; }
        public string Address { get; set; }
        public int CountryId { get; set; }
        public int IsActive { get; set; }
    }
}
