using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GREPO
{
    public class WSref
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public string Description { get; set; }
        public int Plus { get; set; }
        public int Minus { get; set; }
        public List<Comment> Comments { get; set; } = new List<Comment>();
    }
}
