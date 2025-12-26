using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REPO
{
    public class Comment
    {
        public int? Id { get; set; }
        public DateTime? Stamp { get; set; }
        public string? Commtext { get; set; }
        public int WSrefId { get; set; }
    }
}
