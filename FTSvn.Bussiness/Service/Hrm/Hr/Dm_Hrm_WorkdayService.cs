//using AutoMapper;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using MapsterMapper;
using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IDm_Hrm_WorkdayService : IService<Dm_Hrm_Workday>
    {
        Task<PageView<Dm_Hrm_WorkdayModel>> GetWorkDayForLeave(Dictionary<string, object>? parameters = null);
    }
    public class Dm_Hrm_WorkdayService : Service<Dm_Hrm_Workday>, IDm_Hrm_WorkdayService
    {
        public Dm_Hrm_WorkdayService(IMapper mapper, IDm_Hrm_WorkdayRepository repository)
            : base(repository, mapper)
        {

        }

        public new async Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null) where TView : class, new()
        {
            // 1. Gọi Repository để lấy Business Model
            var entities = await _repository.GetAll<TView>();
            return entities;
            //// 2. Chuyển Business Model sang DTO để trả về client
            //return _mapper.Map<List<Dm_Hrm_WorkdayModel>>(entities);
        }
        // --- HÀM GET ALL PAGING ---
        public new async Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null) where TView : class, new()
        {
            // Tầng Service không nên thực hiện logic phân trang và filter,
            // mà nên ủy quyền cho Repository

            // 1. Gọi Repository để lấy dữ liệu phân trang (đã được lọc)
            PageView<TView> pagedData = await _repository.GetAllPagingAsync<TView>(parameters);
            return pagedData;
            // 2. Chuyển đổi Items (List<Dm_Hr_Leave_Reason>) thành List<Dm_Hr_Leave_ReasonModel>
            //PageView <Dm_Hrm_WorkdayModel> PageViewModel = new PageView<Dm_Hrm_WorkdayModel>()
            //{
            //    Total = pagedData.Total,
            //    Items = _mapper.Map<List<Dm_Hrm_WorkdayModel>>(pagedData.Items),
            //};
            //return PageViewModel;
        }

        public async Task<PageView<Dm_Hrm_WorkdayModel>> GetWorkDayForLeave(Dictionary<string, object>? parameters = null)
        {
            Dm_Hrm_WorkdayRepository? workDayRepo = _repository as Dm_Hrm_WorkdayRepository;
            if (_repository is null || workDayRepo is null)
            {
                return new PageView<Dm_Hrm_WorkdayModel>()
                {
                    Total = 0,
                    Items = new List<Dm_Hrm_WorkdayModel>(),
                    SelectedItems = new List<Dm_Hrm_WorkdayModel>(),
                };
            }
            // 1. Gọi Repository để lấy dữ liệu phân trang (đã được lọc)
            PageView<Dm_Hrm_WorkdayModel> pagedData = await workDayRepo.GetWorkDayForLeaveAsync(parameters);
            return pagedData;
            // 2. Chuyển đổi Items (List<Dm_Hrm_Workday>) thành List<Dm_Hrm_WorkdayModel>
            //PageView<Dm_Hrm_WorkdayModel> PageViewModel = new PageView<Dm_Hrm_WorkdayModel>()
            //{
            //    Total = pagedData.Total,
            //    Items = _mapper.Map<List<Dm_Hrm_WorkdayModel>>(pagedData.Items),
            //};
            //return PageViewModel;
        }


    }
}
