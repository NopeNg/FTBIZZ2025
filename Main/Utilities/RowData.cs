using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Utilities
{
    public class RowData<T> where T : class
    {
        public T row { get; set; } = default!;
        public RowState _state { get; set; } = RowState.Unchanged;
        public List<string> _modifields { get; set; } = new();
    }
}
