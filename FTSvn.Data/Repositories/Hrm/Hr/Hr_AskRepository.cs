using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Newtonsoft.Json;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_AskRepository : Repository<Hr_Ask>, IHr_AskRepository
    {
        public Hr_AskRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<PageView<TView>> GetHrAskData<TView>(GridRequest request) where TView : class
        {
            string position_id = request.Param.GetValue<string>("position_id", string.Empty);
            string employee_id_level = request.Param.GetValue<string>("employee_id_level", string.Empty);
            string employee_id = request.Param.GetValue<string>("employee_id", string.Empty);

            if (string.IsNullOrWhiteSpace(employee_id))
            {
                return new PageView<TView>
                {
                    Total = 0,
                    Items = new List<TView>()
                };
            }

            DateTime maxtime = DateTime.Today;

            string sql = @"
                Select MAX(DAY_START) AS DAY_START 
                FROM HR_ASK_TRAN WHERE EMPLOYEE_ID = @EMPLOYEE_ID 
                GROUP BY EMPLOYEE_ID
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employee_id);
            object value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
            if (value != null)
            {
                maxtime = Convert.ToDateTime(value);
            }

            sql = @"
                select HR_ASK_TRAN.EMPLOYEE_ID, HR_ASK_TRAN.DAY_START, HR_ASK_TRAN.DAY_END, HR_ASK_TRAN_DETAIL.HR_ASK_ID, DM_HR_ASK.HR_ASK_NAME, DM_HR_ASK.ASK_SHORT_NAME, HR_ASK_TRAN_DETAIL.TOTAL_POINT from HR_ASK_TRAN 
                left join HR_ASK_TRAN_DETAIL on HR_ASK_TRAN.PR_KEY = HR_ASK_TRAN_DETAIL.FR_KEY 
                LEFT JOIN DM_HR_ASK ON HR_ASK_TRAN_DETAIL.HR_ASK_ID = DM_HR_ASK.HR_ASK_ID
                WHERE HR_ASK_TRAN.EMPLOYEE_ID = @EMPLOYEE_ID AND HR_ASK_TRAN.DAY_START = @DAY_START
            ";
            cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employee_id);
            _ftsMain.DbMain.AddParameter(cmd, "DAY_START", DbType.Date, maxtime);
            DataTable dt_actual = _ftsMain.DbMain.LoadDataTable(cmd, "HR_ASK_POSITION");

            DataTable dt_target = new DataTable("HR_ASK_POSITION");
            if (!string.IsNullOrWhiteSpace(position_id))
            {
                sql = @"
                    Select DISTINCT ASK_POS.POSITION_ID, ASK_POS.HR_ASK_ID, DM_HR_ASK.HR_ASK_NAME, DM_HR_ASK.ASK_SHORT_NAME, POINT_STD.POINT_TARGET, 0 as TOTAL_POINT
                    from HR_ASK_POSITION ASK_POS
                    LEFT JOIN HR_ASK_POSITION_POINT_STD POINT_STD ON POINT_STD.POSITION_ID = ASK_POS.POSITION_ID 
	                   AND POINT_STD.EMPLOYEE_LEVEL_ID = ASK_POS.EMPLOYEE_LEVEL_ID
	                   AND POINT_STD.HR_ASK_ID = ASK_POS.HR_ASK_ID
                    LEFT JOIN DM_HR_ASK ON DM_HR_ASK.HR_ASK_ID = ASK_POS.HR_ASK_ID
                    WHERE ASK_POS.POSITION_ID = @POSITION_ID AND YEAR(POINT_STD.DATE_EFFECTIVED) = YEAR(GETDATE())
                ";
                if (!string.IsNullOrEmpty(employee_id_level))
                {
                    sql += @" AND ASK_POS.EMPLOYEE_LEVEL_ID = @EMPLOYEE_LEVEL_ID ";
                }
                cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "POSITION_ID", DbType.String, position_id);
                _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_LEVEL_ID", DbType.String, employee_id_level);
                dt_target = _ftsMain.DbMain.LoadDataTable(cmd, "HR_ASK_POSITION");
            }

            DataTable dt = new DataTable("HR_ASK");
            dt.Columns.Add("HR_ASK_ID", typeof(string));
            dt.Columns.Add("HR_ASK_NAME", typeof(string));
            dt.Columns.Add("ASK_SHORT_NAME", typeof(string));
            dt.Columns.Add("ASK_DISPLAY", typeof(string));
            dt.Columns.Add("POINT_TARGET", typeof(decimal));
            dt.Columns.Add("TOTAL_POINT", typeof(decimal));

            if (dt_target.Rows.Count > 0)
            {
                foreach (DataRow row in dt_target.Rows)
                {
                    string display = row["ASK_SHORT_NAME"].ToString();
                    if (string.IsNullOrEmpty(display.Trim()) || row["ASK_SHORT_NAME"] == null || row["ASK_SHORT_NAME"] == DBNull.Value)
                    {
                        display = row["HR_ASK_NAME"].ToString();
                    }
                    dt.Rows.Add(row["HR_ASK_ID"].ToString(), row["HR_ASK_NAME"].ToString(), row["ASK_SHORT_NAME"].ToString(), display, 0, 0);
                }
            }
            else
            {
                if (dt_actual.Rows.Count > 0)
                {
                    foreach (DataRow row in dt_actual.Rows)
                    {
                        string display = row["ASK_SHORT_NAME"].ToString();
                        if (string.IsNullOrEmpty(display.Trim()) || row["ASK_SHORT_NAME"] == null || row["ASK_SHORT_NAME"] == DBNull.Value)
                        {
                            display = row["HR_ASK_NAME"].ToString();
                        }
                        dt.Rows.Add(row["HR_ASK_ID"].ToString(), row["HR_ASK_NAME"].ToString(), row["ASK_SHORT_NAME"].ToString(), display, 0, 0);
                    }
                }
            }

            foreach (DataRow row in dt.Rows)
            {
                DataRow[] foundtarget = dt_target.Select("HR_ASK_ID = '" + row["HR_ASK_ID"] + "'");
                if (foundtarget.Length > 0)
                {
                    row["POINT_TARGET"] = foundtarget[0]["POINT_TARGET"];
                }

                DataRow[] foundactual = dt_actual.Select("HR_ASK_ID = '" + row["HR_ASK_ID"] + "'");
                if (foundactual.Length > 0)
                {
                    row["TOTAL_POINT"] = foundactual[0]["TOTAL_POINT"];
                }
            }

            List<TView> items = JsonConvert.DeserializeObject<List<TView>>(JsonConvert.SerializeObject(dt)) ?? new List<TView>();

            return new PageView<TView>
            {
                Total = items.Count,
                Items = items
            };
        }
    }
}
