using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Utilities
{
    public class GridRequest
    {
        // Tham số phân trang (bắt buộc)
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int Skip { get; set; } = -1;
        public int Take { get; set; } = -1;
        /// <summary>
        /// IsMerge: true => Tác dụng gộp dữ liệu trên grid data của các trang vừa load.
        /// IsMerge: false => Trang nào chỉ load và hiển thị grid trên trang hiện tại, không lưu các trang trước đó, 
        /// </summary>
        public bool IsMerge { get; set; }
        public IEnumerable<SortColumn>? Sorts { get; set; }
        public string SortDefault { get; private set; } = string.Empty;
        public IEnumerable<Filter>? Filters { get; set; }
        public Dictionary<string, object> Param { get; set; } = new Dictionary<string, object>();
        public string Table { get; set; } = string.Empty;
        public UssingAlias filterAlias = UssingAlias.Off;
        public void SetDefaultSort(string defaultSort)
        {
            this.SortDefault = defaultSort;
        }
    }
    public enum Operator
    {
        None,           // Không lọc
        Equal,          // =
        NotEqual,       // != hoặc <>
        GreaterThan,    // >
        GreaterThanOrEqual, // >=
        LessThan,       // <
        LessThanOrEqual,// <=
        In,             // IN
        Like            // LIKE / Contains
    }
    public class SortColumn
    {
        public string Field { get; set; } = string.Empty;
        public string Dir { get; set; } = string.Empty;
        public bool Groupable { get; set; } = false;
    }
    public enum FilterLogic
    {
        And,
        Or
    }
    public class Filter
    {
        public string Field { get; set; } = string.Empty;
        public Operator? Opera { get; set; } = Operator.Equal;
        public object? Value { get; set; }
        public byte Comma { get; set; } = 0;
        // --- Bổ sung phục vụ AND / OR lồng nhau ---
        public FilterLogic Logic { get; set; } = FilterLogic.And; // Mặc định là AND trong nhóm
        public List<Filter>? Filters { get; set; }
    }
    public enum FilterWhere
    {
        None, /* Tắt where */
        AndEmpty, /* AND 1=1 */
        AndAll, /* AND 1=1 */
        WhereEmpty,  /* WHERE 1=0 */
        WhereAll /* WHERE 1=1 */
    }
    public enum UssingAlias
    {
        Off, /* Tắt */
        On  /* Bật */
    }
}
