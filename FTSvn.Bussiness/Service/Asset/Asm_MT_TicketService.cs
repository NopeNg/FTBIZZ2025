using FTSvn.Bussiness.Fms;
using FTSvn.Data.Entities.Asset;
using FTSvn.Data.Repositories.Asset;
using Main;
using Main.Utilities;
using MapsterMapper;
using Share.Asset;
using Share.Asset.MT_Ticket;
using Share.Auth;
using Share.Constants;
using Share.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Bussiness.Service.Asset
{
    public class Asm_MT_TicketService : Service<Asm_MT_Ticket>, IAsm_MT_TicketService
    {
        private readonly IAsm_MT_TicketRepository _asmRepo;
        public Asm_MT_TicketService(IAsm_MT_TicketRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _asmRepo = repository;
        }

        public async Task<List<Asm_MT_TicketModel>> GetListAsmMtTicket(string AssetsType, int Month, int Year)
        {
            return await _asmRepo.getListMTtTicket(AssetsType, Month, Year);
        }

        public async Task<Asm_MT_Ticket> GetPrKeyTicketAsync(Guid PR_KEY)
        {
            return await _asmRepo.GetInfoTicket(PR_KEY);
        }
        public async Task<Result> UpdateTicket(Asm_MT_TicketModel model)
        {
            Exception? except = null;
            bool _hasError = false, isNew = false;

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                Asm_MT_Ticket ticket = await _asmRepo.GetInfoTicket(Guid.Parse(model.PR_KEY.ToString()));
                if (ticket == null)
                {
                    ticket = new Asm_MT_Ticket();
                    isNew = true;
                    ticket.PR_KEY = model.PR_KEY;
                    ticket.ASSETS_ID = model.ASSETS_ID;
                    ticket.TICKET_DATE = model.TICKET_DATE ?? DateTime.Now.Date;
                    ticket.TICKET_TYPE_ID = model.TICKET_TYPE_ID;
                    ticket.JOB_TRAN_STATUS_ID = model.JOB_TRAN_STATUS_ID;
                    ticket.ACTIVE = true;
                    ticket.FR_KEY_STEP = Guid.Empty;
                    ticket.IS_INTERNAL = true;
                    ticket.IS_ISSUE = false;
                    if(model.TICKET_TYPE_ID == "ISSUE")
                    {
                        ticket.IS_ISSUE = true;
                    }
                    ticket.EMPLOYEE_ID = model.EMPLOYEE_ID;
                }
                ticket.PROCESS_NOTE = model.PROCESS_NOTE;
                ticket.DESCRIPTION = model.DESCRIPTION;
                ticket.COMPLETE_DATE = model.COMPLETE_DATE;
                ticket.START_PROCESS_DATE = model.START_PROCESS_DATE;
                ticket.EFFORT_HOUR = model.EFFORT_HOUR;
                ticket.TICKET_STATUS_ID = model.TICKET_STATUS_ID;
                ticket.JOB_TRAN_ID = "MAINTENANCE_TICKET";

                int resultTime = 100;
                if (isNew)
                {
                    resultTime = await _repository.Insert(ticket, tran);
                }
                else
                {
                    resultTime = await _repository.Update(ticket, tran);
                }
                await _repository.CommitTransactionAsync(tran);
                return new Result(0, "MSG_SUCCESS");
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), except);
            }
        }
    }
}
