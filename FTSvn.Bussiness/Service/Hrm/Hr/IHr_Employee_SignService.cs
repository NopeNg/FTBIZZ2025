using FTSvn.Data.Entities.Hrm.Hr;
using Main;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Employee_SignService : IService<Hr_Employee_Sign>
    {
        Task<Hr_Employee_Sign> SaveSignAsync(string? mySignUserId);
    }
}

