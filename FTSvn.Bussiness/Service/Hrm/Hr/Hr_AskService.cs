using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Newtonsoft.Json;
using Share.Hrm.Hr;
using System.Threading.Tasks;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_AskService
    { 
        Task<PageView<TView>> GetHrAsk<TView>(GridRequest request) where TView : class;
    }

    public class Hr_AskService : IHr_AskService
    {
        private readonly IHr_AskRepository _hrAskRepository;

        public Hr_AskService(IHr_AskRepository hrAskRepository)
        {
            _hrAskRepository = hrAskRepository;
        }

        public async Task<PageView<TView>> GetHrAsk<TView>(GridRequest request) where TView : class
        {
            return await _hrAskRepository.GetHrAskData<TView>(request);
        }
    }
}
