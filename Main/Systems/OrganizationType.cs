namespace Main.Systems
{
    public static class OrganizationType {
        public static string CORP = "01";
        public static string COMPANY = "02";
        public static string INDEPENDANT_ORGANIZATION = "03";
        public static string DEPENDANT_ORGANIZATION = "04";

        //public static List<ItemCombobox> GetOrganizationTypeList(FTSMain ftsmain) {
        //    List<ItemCombobox> list = new List<ItemCombobox>();
        //    list.Add(new ItemCombobox(CORP, ftsmain.MsgManager.GetMessage("ORGANIZATION_TYPE_" + CORP)));
        //    list.Add(new ItemCombobox(COMPANY, ftsmain.MsgManager.GetMessage("ORGANIZATION_TYPE_" + COMPANY)));
        //    list.Add(new ItemCombobox(INDEPENDANT_ORGANIZATION,
        //        ftsmain.MsgManager.GetMessage("ORGANIZATION_TYPE_" + INDEPENDANT_ORGANIZATION)));
        //    list.Add(new ItemCombobox(DEPENDANT_ORGANIZATION, ftsmain.MsgManager.GetMessage("ORGANIZATION_TYPE_" + DEPENDANT_ORGANIZATION)));
        //    return list;
        //}

        //public static DataTable GetDataTable(FTSMain ftsmain)
        //{
        //    DataTable dt = new DataTable();
        //    dt.TableName = "DM_ORGANIZATION_TYPE";
        //    dt.Columns.Add("ID", typeof(string));
        //    dt.Columns.Add("NAME", typeof(string));
        //    dt.Rows.Add(CORP, ftsmain.MsgManager.GetMessage("ORGANIZATION_TYPE_" + CORP));
        //    dt.Rows.Add(COMPANY, ftsmain.MsgManager.GetMessage("ORGANIZATION_TYPE_" + COMPANY));
        //    dt.Rows.Add(INDEPENDANT_ORGANIZATION, ftsmain.MsgManager.GetMessage("ORGANIZATION_TYPE_" + INDEPENDANT_ORGANIZATION));
        //    dt.Rows.Add(DEPENDANT_ORGANIZATION, ftsmain.MsgManager.GetMessage("ORGANIZATION_TYPE_" + DEPENDANT_ORGANIZATION));

        //    dt.AcceptChanges();
        //    dt.PrimaryKey = new DataColumn[] { dt.Columns["ID"] };
        //    return dt;
        //}
    }
}