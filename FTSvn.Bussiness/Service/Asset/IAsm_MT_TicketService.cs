using FTSvn.Data.Entities.Asset;
using Main;
using Share.Asset;
using Share.Asset.MT_Ticket;
using Share.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Asset
{
    public interface IAsm_MT_TicketService : IService<Asm_MT_Ticket>
    {
        Task<List<Asm_MT_TicketModel>> GetListAsmMtTicket(string AssetsType, int Month, int Year);

        Task<Asm_MT_Ticket> GetPrKeyTicketAsync(Guid PR_KEY);

        Task<Result> UpdateTicket(Asm_MT_TicketModel model);
    }
}
