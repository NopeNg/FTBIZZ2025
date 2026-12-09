using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.JobTran;
using Main;
using MapsterMapper;
using Share.Constants;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IFcm_Job_Tran_ConfigService : IService<Fcm_Job_Tran_Config>
    {
        Task<List<Fcm_Message>> GetMessageByIdlist(params string[] ids);
    }
    public class Fcm_Job_Tran_ConfigService : Service<Fcm_Job_Tran_Config>, IFcm_Job_Tran_ConfigService
    {
        public Fcm_Job_Tran_ConfigService(IFcm_Job_Tran_ConfigRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
        }

        public async Task<List<Fcm_Message>> GetMessageByIdlist(params string[] ids)
        {
            if (ids == null || ids.Length == 0)
                throw new Exception(SysErrors.ArgumentInvaid);
            if(_repository is IFcm_Job_Tran_ConfigRepository repo)
            {
                return await repo.GetMessageByIdlist(ids);
            }
            return new List<Fcm_Message>();
        }
    }
}
