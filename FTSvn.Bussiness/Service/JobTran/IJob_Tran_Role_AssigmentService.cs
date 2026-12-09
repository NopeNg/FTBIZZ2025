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
    public interface IJob_Tran_Role_AssigmentService: IService<Job_Tran_Role_Assigment> {
        Task<List<RoleAssigment>> GetAllActiveAsync();
    }
    public class Job_Tran_Role_AssigmentService : Service<Job_Tran_Role_Assigment>, IJob_Tran_Role_AssigmentService
    {
        private readonly IJob_Tran_Role_AssigmentRepository _repo;
        public Job_Tran_Role_AssigmentService(IJob_Tran_Role_AssigmentRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            _repo = repo;
        }

        public async Task<List<RoleAssigment>> GetAllActiveAsync()
        {
            return await _repo.GetAllActiveAsync();
        }
    }
}
