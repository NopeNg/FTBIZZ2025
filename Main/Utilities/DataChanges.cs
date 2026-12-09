using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Utilities
{
    public class DataChanges<T> where T : class
    {
        public List<RowData<T>> data { get; set; } = new();
        public List<string> _allModifields { get; set; } = new();
        public static DataChanges<T> From(dynamic dataChanges)
        {
            if (dataChanges == null) return new DataChanges<T>();

            var result = new DataChanges<T>();

            // Map danh sách cột tổng hợp
            result._allModifields = dataChanges._allModifields ?? new List<string>();

            // Map danh sách hàng
            if (dataChanges.data != null)
            {
                foreach (var item in dataChanges.data)
                {
                    result.data.Add(new RowData<T>
                    {
                        row = item.row,
                        _state = (RowState)(int)item._state,
                        _modifields = item._modifields ?? new List<string>()
                    });
                }
            }

            return result;
        }
    }
}
