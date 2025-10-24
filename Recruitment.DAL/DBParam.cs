using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.DAL
{
    public class DBParam
    {
        public string Name { get; set; }
        public object Value { get; set; }
        public ParameterDirection Direction { get; set; }

        public DBParam(string name, object value, ParameterDirection direction)
        {
            Name = name;
            Value = value;
            Direction = direction;
        }
    }
}
