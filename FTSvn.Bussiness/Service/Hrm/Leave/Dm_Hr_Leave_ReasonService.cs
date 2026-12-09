using Azure.Core;
using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.Hrm.Leave;
//using AutoMapper;
using Main;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Share.Hrm.Leave;

namespace FTSvn.Bussiness.Service.Hrm.Leave
{
    public class Dm_Hr_Leave_ReasonService : Service<Dm_Hr_Leave_Reason>, IDm_Hr_Leave_ReasonService
    {
        private readonly IDm_Hr_Leave_ReasonRepository _repo;
        public Dm_Hr_Leave_ReasonService(IDm_Hr_Leave_ReasonRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
            _repo = repository;
        }
        public override async Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null)
        {
            // 1. Gọi Repository để lấy Business Model
            var entities = await _repo.GetAll<TView>();
            return entities;
            //// 2. Chuyển Business Model sang DTO để trả về client
            //return _mapper.Map<List<TView>>(entities);
        }
        // --- HÀM GET ALL PAGING ---
        public override async Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null)
        {
            // Tầng Service không nên thực hiện logic phân trang và filter,
            // mà nên ủy quyền cho Repository

            // 1. Gọi Repository để lấy dữ liệu phân trang (đã được lọc)
            PageView<TView> pagedData = await _repo.GetAllPagingAsync<TView>(parameters);
            return pagedData;

            //// 2. Chuyển đổi Items (List<Dm_Hr_Leave_Reason>) thành List<Dm_Hr_Leave_ReasonModel>
            //PageView<Dm_Hr_Leave_ReasonModel> PageViewModel = new PageView<Dm_Hr_Leave_ReasonModel>()
            //{
            //    Total = pagedData.Total,
            //    Items = _mapper.Map<List<Dm_Hr_Leave_ReasonModel>>(pagedData.Items),
            //};
            //return PageViewModel;
        }
        public override async Task<PageView<TView>> GetPagingItems<TView>(Dictionary<string, object>? parameters = null)
        {
            // Tầng Service không nên thực hiện logic phân trang và filter,
            // mà nên ủy quyền cho Repository

            // 1. Gọi Repository để lấy dữ liệu phân trang (đã được lọc)
            PageView<TView> pagedData = await _repo.GetPagingItemsAsync<TView>(parameters);
            return pagedData;

            //// 2. Chuyển đổi Items (List<Dm_Hr_Leave_Reason>) thành List<Dm_Hr_Leave_ReasonModel>
            //PageView<Dm_Hr_Leave_ReasonModel> PageViewModel = new PageView<Dm_Hr_Leave_ReasonModel>()
            //{
            //    Total = pagedData.Total,
            //    Items = _mapper.Map<List<Dm_Hr_Leave_ReasonModel>>(pagedData.Items),
            //};
            //return PageViewModel;
        } 
        public async Task<PageView<TView>> GetLeaveResasonForDay<TView>(GridRequest request) where TView : class
        {
            if (_repo is IDm_Hr_Leave_ReasonRepository leaveRepository)
            {
                return await leaveRepository.GetLeaveResasonForDay<TView>(request);
            }

            return new PageView<TView>();
        }
    }
}
