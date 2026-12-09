//using AutoMapper;
using FTSvn.Bussiness.Service.Hrm;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories;
using FTSvn.Data.Repositories.Hrm.Hr;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Main.Dtos;
using Main.Extensions;
using MapsterMapper;
using Org.BouncyCastle.Crypto;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FTSvn.Data.Repositories.Hrm.Hr.Hr_Employee_Info_ViewRepository;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IJT_FrKey_StepService : IService<JT_FrKey_Step>
    {
        Task<PageView<NextStepDto>> GetNextStepAsync(Dictionary<string, object>? parameters = null);
        Task<List<JT_FrKey_StepModel>> GetDataByHashAsync(string hashlist);
        Task<Dictionary<string, string>> GetOrCreate(Dictionary<string, HashStepMap> hashInfoMap);
        Task<Dictionary<Guid, string>> GetListStepByIds(string[] ids);
        Task<List<FrKey_Step>> GetListStepByIdAsync(Guid id);
    }
    public class JT_FrKey_StepService : Service<JT_FrKey_Step>, IJT_FrKey_StepService
    {
        private readonly IJT_FrKey_StepRepository _jt_FrKey;
        public JT_FrKey_StepService(IJT_FrKey_StepRepository jt_FrKey, IMapper mapper)
            : base(jt_FrKey, mapper)
        {
            _jt_FrKey = jt_FrKey;
        }

        public async Task<PageView<NextStepDto>> GetNextStepAsync(Dictionary<string, object>? parameters = null)
        {
            if (_jt_FrKey is null)
            {
                return new PageView<NextStepDto>()
                {
                    Total = 0,
                    Items = new List<NextStepDto>(),
                    SelectedItems = new List<NextStepDto>()
                };
            }
            var pagedData = await _jt_FrKey.GetNextStepAsync(parameters);

            // Dữ liệu sau dòng này sẽ CHỈ có các key: WORKDAY_ID, WORKDAY_NAME, LOT
            // Các cột khác sẽ KHÔNG tồn tại trong object
            //var filteredItems = _mapper.Map<List<Dm_Hrm_WorkdayModel>>(pagedData.Items)
            //                           .ToOnlyColumns(new List<string> { "WORKDAY_ID", "WORKDAY_NAME", "LOT" });

            return pagedData;
        }

        public async Task<List<JT_FrKey_StepModel>> GetDataByHashAsync(string hashlist)
        {
            if (string.IsNullOrWhiteSpace(hashlist))
            {
                return new List<JT_FrKey_StepModel>();
            }
            return await _jt_FrKey.GetDataByHash(hashlist);
        }
        public async Task<Dictionary<string, string>> GetOrCreate(Dictionary<string, HashStepMap> hashInfoMap)
        {
            // 3. Load 1 cục toàn bộ các unique datahash từ DB lên
            string combinedHashes = string.Join(",", hashInfoMap.Keys);
            List<JT_FrKey_StepModel> frSteplist = await this.GetDataByHashAsync(combinedHashes);

            // Map nhanh dữ liệu đã có trong DB: datahash -> FR_KEY_STEP
            var hashToFrKeyMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (JT_FrKey_StepModel r in frSteplist)
            {
                string hash = r.DATA_HASH ?? string.Empty;
                string frKey = r.FR_KEY_STEP.ToString() ?? string.Empty;
                if (!string.IsNullOrEmpty(hash) && !string.IsNullOrEmpty(frKey) && !hashToFrKeyMap.ContainsKey(hash))
                {
                    hashToFrKeyMap[hash] = frKey;
                }
            }

            List<JT_FrKey_StepModel> newFrSteps = new();
            // 4. Duyệt qua danh sách hash trong map: cái nào chưa có trong DB thì AddNew tạo mới
            foreach (var kvp in hashInfoMap)
            {
                string datahash = kvp.Key;
                var info = kvp.Value;

                if (hashToFrKeyMap.ContainsKey(datahash)) continue;

                JT_FrKey_StepModel rstep = new();
                Guid newFrKey = Guid.CreateVersion7();
                rstep.FR_KEY_STEP = newFrKey;
                rstep.LIST_VIEW = info.ListView;
                rstep.LIST_STEP = info.UpdateStepJson;
                rstep.DATA_HASH = datahash;
                hashToFrKeyMap[datahash] = newFrKey.ToString();
                newFrSteps.Add(rstep);
            }
            if (newFrSteps.Count > 0)
            {
                await this.Create(newFrSteps);
            }
            return hashToFrKeyMap;
        }
        
        public async Task<Dictionary<Guid, string>> GetListStepByIds(string[] ids)
        {
            var models = await _jt_FrKey.GetByIdlist<JT_FrKey_StepModel>(ids);
            if (models == null || !models.Any())
                return new Dictionary<Guid, string>();

            return models.ToDictionary(x => x.FR_KEY_STEP, x => x.LIST_STEP);
        }

        public async Task<List<FrKey_Step>> GetListStepByIdAsync(Guid id)
            => await _jt_FrKey.GetListStepById(id);

    }


}
