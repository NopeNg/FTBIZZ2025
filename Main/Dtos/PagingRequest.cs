using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Dtos
{
    public class PagingRequest
    {
        public int skip { get; set; }
        public int take { get; set; }
        public string? keyword { get; set; }
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
    }
}
