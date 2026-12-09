//using AutoMapper;
using FTSvn.Bussiness.Service.Hrm;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Main.Dtos;
using MapsterMapper;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IJobStatusService : IService<Job_Tran_Status>
    {

    }
    public class JobStatusService : Service<Job_Tran_Status>, IJobStatusService
    {
        //private readonly IMapper _mapper;
        //private readonly IJobStatusRepository _repository;
        public JobStatusService(IJobStatusRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
            //_mapper = mapper;
            //_repository = repository;
        }

        public override async Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null)
        {
            // 1. Gọi Repository để lấy Business Model
            var entities = await _repository.GetAll<TView>();
            return entities;
            // 2. Chuyển Business Model sang DTO để trả về client
            //return _mapper.Map<List<JobTranStatusModel>>(entities);
        }
        public override async Task<PageView<TView>> GetAllData<TView>(Dictionary<string, object>? parameters = null)
        {
            // Tầng Service không nên thực hiện logic phân trang và filter,
            // mà nên ủy quyền cho Repository

            // 1. Gọi Repository để lấy dữ liệu phân trang (đã được lọc)
            PageView<TView> pagedData = await _repository.GetAllDataAsync<TView>(parameters);
            return pagedData;

            // 2. Chuyển đổi Items (List<Job_Tran_Status>) thành List<JobTranStatusModel>
            //PageView<JobTranStatusModel> PageViewModel = new PageView<JobTranStatusModel>()
            //{
            //    Total = pagedData.Total,
            //    Items = _mapper.Map<List<JobTranStatusModel>>(pagedData.Items),
            //};
            //return PageViewModel;
        }
        
        // --- HÀM GET ALL PAGING ---
        public override async Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null)
        {
            // Tầng Service không nên thực hiện logic phân trang và filter,
            // mà nên ủy quyền cho Repository

            // 1. Gọi Repository để lấy dữ liệu phân trang (đã được lọc)
            PageView<TView> pagedData = await _repository.GetAllPagingAsync<TView>(parameters);
            return pagedData;

            // 2. Chuyển đổi Items (List<Job_Tran_Status>) thành List<JobTranStatusModel>
            //PageView<JobTranStatusModel> PageViewModel = new PageView<JobTranStatusModel>()
            //{
            //    Total = pagedData.Total,
            //    Items = _mapper.Map<List<JobTranStatusModel>>(pagedData.Items),
            //};
            //return PageViewModel;
        }
    }
}
