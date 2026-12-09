using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Utilities;
using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IDm_Hr_Holiday_InfoRepository : IRepository<Dm_Hr_Holiday_Info> {
        bool IsHoliday(DateTime dateHoliday);
        Task<List<Holiday>> GetListHoliday(DateTime minStart, DateTime maxEnd);
    }
    public class Dm_Hr_Holiday_InfoRepository : Repository<Dm_Hr_Holiday_Info>, IDm_Hr_Holiday_InfoRepository
    {
        public Dm_Hr_Holiday_InfoRepository(FTSMain FtsMain) : base(FtsMain) { }
        public bool IsHoliday(DateTime dateHoliday)
        {
            string sql = @"
                SELECT CASE 
                    WHEN EXISTS (
                        SELECT 1
                        FROM DM_HR_HOLIDAY_INFO
                        WHERE @DATE BETWEEN HOLIDAY_START AND HOLIDAY_END
                    )
                    THEN 1 ELSE 0
                END";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "DATE", DbType.Date, dateHoliday.Date);
            object? result = _ftsMain.DbMain.ExecuteScalar(cmd);
            return Convert.ToInt32(result) == 1;
        }
        public async Task<List<Holiday>> GetListHoliday(DateTime minStart, DateTime maxEnd)
        {
            string sql = @$"
                select HOLIDAY_ID, HOLIDAY_YEAR, HOLIDAY_START, HOLIDAY_END 
                from DM_HR_HOLIDAY_INFO
                where HOLIDAY_YEAR >= {Functions.PeriodYear(minStart)} and HOLIDAY_YEAR <= {Functions.PeriodYear(maxEnd)}
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            var result = await _ftsMain.DbMain.LoadEntitiesAsync<Holiday>(cmd);
            return result;
        }
    }
}
