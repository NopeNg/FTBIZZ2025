using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.JobTran;
using Main;
using MapsterMapper;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IJob_TransactionService : IService<Job_Transaction>
    {
        Task<List<TransactionProcess>> GetTransactionProcess(List<FrKeyRefRequest> requests);
    }
    public class Job_TransactionService : Service<Job_Transaction>, IJob_TransactionService
    {
        public Job_TransactionService(IJob_TransactionRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
        }
        public async Task<List<TransactionProcess>> GetTransactionProcess(List<FrKeyRefRequest> requests)
        {
            if(_repository is IJob_TransactionRepository repository)
            {
                return await repository.GetTransactionProcess(requests);
            }
            return new List<TransactionProcess>();
        }
    }
}
