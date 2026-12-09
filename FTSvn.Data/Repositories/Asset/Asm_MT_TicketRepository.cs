using FTSvn.Data.Entities.Asset;
using FTSvn.Data.Entities.Asset.DanhMuc;
using FTSvn.Data.Repositories.Asset.DanhMuc;
using Main;
using Share.Asset;
using Share.Asset.MT_Ticket;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Asset
{
    public interface IAsm_MT_TicketRepository : IRepository<Asm_MT_Ticket>
    {
        //Task<List<Asm_Dm_Assets_GroupModel>> GetListAssetGroup();
        Task<List<Asm_MT_TicketModel>> getListMTtTicket(string AssetsType, int Month, int Year);

        Task<Asm_MT_Ticket> GetInfoTicket(Guid PR_KEY);
    }

    public class Asm_MT_TicketRepository : Repository<Asm_MT_Ticket>, IAsm_MT_TicketRepository
    {
        public Asm_MT_TicketRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<Asm_MT_TicketModel>> getListMTtTicket(string AssetsType, int Month, int Year)
        {
            string sql = $@"select PR_KEY, TICKET.ASSETS_ID,ASSETS_NAME, JOB_TRAN_STATUS_ID, EMPLOYEE_ID_CHECK, TICKET.EMPLOYEE_ID, EMPLOYEE_ID_APPROVED,
                                    EMPLOYEE_RESPONSIBLE_ID, INFO.EMPLOYEE_NAME, INFO_CHECK.EMPLOYEE_NAME EMPLOYEE_NAME_CHECK, 
                                    INFO_APP.EMPLOYEE_NAME EMPLOYEE_NAME_APPROVED, INFO_RES.EMPLOYEE_NAME EMPLOYEE_RESPONSIBLE_NAME, CREATE_DATE, 
                                    START_PROCESS_DATE, COMPLETE_DATE, PROCESS_NOTE, DESCRIPTION, EFFORT_HOUR, TICKET_DATE,BEFORE_IMG, AFTER_IMG
                            from ASM_MT_TICKET TICKET
                            left join ASM_ASSETS ASM on ASM.ASSETS_ID = TICKET.ASSETS_ID
                            LEFT JOIN HR_EMPLOYEE_INFO INFO_CHECK on INFO_CHECK.EMPLOYEE_ID = EMPLOYEE_ID_CHECK
                            LEFT JOIN HR_EMPLOYEE_INFO INFO_APP on INFO_APP.EMPLOYEE_ID = EMPLOYEE_ID_APPROVED
                            LEFT JOIN HR_EMPLOYEE_INFO INFO_RES on INFO_RES.EMPLOYEE_ID = EMPLOYEE_RESPONSIBLE_ID
                            LEFT JOIN HR_EMPLOYEE_INFO INFO on INFO.EMPLOYEE_ID = TICKET.EMPLOYEE_ID ";
            sql += " WHERE TICKET_TYPE_ID = @TICKET_TYPE_ID AND TICKET_STATUS_ID != ''";
            if(AssetsType == "PLAN")
            {
                sql += " AND MONTH(TICKET_DATE) = @MONTH and YEAR(TICKET_DATE) = @YEAR";
            }

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "TICKET_TYPE_ID", DbType.String, AssetsType);
            _ftsMain.DbMain.AddParameter(cmd, "MONTH", DbType.Int32, Month);
            _ftsMain.DbMain.AddParameter(cmd, "YEAR", DbType.Int32, Year);
            var result = await _ftsMain.DbMain.LoadEntitiesAsync<Asm_MT_TicketModel>(cmd);
            return result.ToList();
        }

        public async Task<Asm_MT_Ticket> GetInfoTicket(Guid PR_KEY)
        {
            string sql = $@"select * from ASM_MT_TICKET where PR_KEY = @PR_KEY";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "PR_KEY", DbType.Guid, PR_KEY);
            List<Asm_MT_Ticket> mt_ticket = await _ftsMain.DbMain.LoadEntitiesAsync<Asm_MT_Ticket>(cmd);
            if (mt_ticket != null && mt_ticket.Count > 0)
            {
                return mt_ticket[0];
            }
            return null!;
        }
    }
}
