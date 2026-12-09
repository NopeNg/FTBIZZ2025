using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using MapsterMapper;
using Share.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_SignService : Service<Hr_Employee_Sign>, IHr_Employee_SignService
    {
        private readonly IHr_Employee_SignRepository _signRepo;

        public Hr_Employee_SignService(
            IMapper mapper,
            IHr_Employee_SignRepository repository) : base(repository, mapper)
        {
            _signRepo = repository;
        }

        public async Task<Hr_Employee_Sign> SaveSignAsync(string? mySignUserId)
        {
            var entity = new Hr_Employee_Sign();
            entity.MY_SIGN_USER_ID = mySignUserId?.Trim() ?? string.Empty;
            entity.EMPLOYEE_ID = UserContext.employeeId;

            await _signRepo.Upsert(
                new List<Hr_Employee_Sign> { entity },
                new List<string> { nameof(Hr_Employee_Sign.MY_SIGN_USER_ID) }
            );

            return entity;
        }
    }
}
