using axRazor.Shared;
using Main.Utilities;

namespace FTSvnWeb.Server.Extensions
{
    public static class AxDataChangesExtensions
    {
        public static DataChanges<T> ToDataChanges<T>(this AxDataChanges<T> ax) where T : class
        {
            if (ax == null) return new DataChanges<T>();

            return new DataChanges<T>
            {
                _allModifields = ax._allModifields ?? new List<string>(),
                data = ax.data?.Select(item => new RowData<T>
                {
                    row = item.row,
                    _state = (RowState)(int)item._state,
                    _modifields = item._modifields ?? new List<string>()
                }).ToList() ?? new List<RowData<T>>()
            };
        }
    }
}
