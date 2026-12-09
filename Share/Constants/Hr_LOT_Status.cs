using System.Data;

namespace Share.Constants
{
    public class Hr_LOT_Status
    {
        public static string LOT1 = "LOT1";
        public static string LOT2 = "LOT2";
        public static string LOT3 = "LOT3";
        public static string LOT4 = "LOT4";
    }

    //public static DataTable Dm_From(FTSMain ftsmain)
    //{
    //    DataTable data = new DataTable("DM_FROM");
    //    data.Columns.Add("ID");
    //    data.Columns.Add("NAME");
    //    data.PrimaryKey = new DataColumn[] { data.Columns["ID"]! };
    //    data.Rows.Add(0, "SA");
    //    data.Rows.Add(1, "CN");
    //    return data;
    //}
    //public static DataTable Dm_To(FTSMain ftsmain)
    //{
    //    DataTable data = new DataTable("DM_TO");
    //    data.Columns.Add("ID");
    //    data.Columns.Add("NAME");
    //    data.PrimaryKey = new DataColumn[] { data.Columns["ID"]! };
    //    data.Rows.Add(0, "CH");
    //    data.Rows.Add(1, "SA");
    //    return data;
    //}
}
