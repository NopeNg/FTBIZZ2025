using Main.Dtos;
using Main.Utilities;
using System.Collections;

namespace Main.Builders
{
    public interface IPushBuilder<T> where T : class
    {
        bool Is_Zalo { get; set; }
        bool Is_Send_Email { get; set; }
        bool Is_Send_FCM { get; set; }
        bool Is_Wecom { get; set; }
        List<T> Models { get; }
        // Dùng IEnumerable để tầng Library không cần biết Job_TransactionModel là gì,
        // nhưng vẫn duyệt qua (foreach) hoặc thao tác danh sách bình thường được.
        IEnumerable Historys { get; }
        IDictionary HistoryDict { get; }
        Dictionary<string, StepInfo> PushDict { get; }
        Func<T, PushTemplate> FuncTemplate { get; }
        Task<IPushBuilder<T>> GetImportInfoAsync(Func<IPushBuilder<T>, Task<Dictionary<string, StepInfo>>> customParser = null!);
        Task<IPushBuilder<T>> GetStepInfoAsync(Func<IPushBuilder<T>, Task<Dictionary<string, StepInfo>>> customParser = null!);
        Task<IPushBuilder<T>> SendFidsAsync();
        Task<IPushBuilder<T>> SendZaloAsync();
        Task<IPushBuilder<T>> SendEmailAsync();
        Task<IPushBuilder<T>> SendWecomAsync();
    }
}
