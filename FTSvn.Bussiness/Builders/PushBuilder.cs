using FirebaseAdmin.Messaging;
using FTSvn.Bussiness.Cache;
using Main;
using Main.Builders;
using Main.Dtos;
using Main.Utilities;
using Share.JobTran;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace FTSvn.Bussiness.Builders
{
    public class PushBuilder<T> : IPushBuilder<T> where T : class
    {
        private readonly IServiceBase _service;
        private readonly List<T> _models;
        private readonly List<Job_TransactionModel> _historys;
        private Dictionary<string, StepInfo> _pushDict = new();
        private Dictionary<(string, string, string), Job_TransactionModel> _historyDict = new();
        

        public bool Is_Zalo { get; set; }
        public bool Is_Send_Email { get; set; }
        public bool Is_Send_FCM { get; set; }
        public bool Is_Wecom { get; set; }
        public List<T> Models => _models;
        public IEnumerable Historys => _historys;
        public IDictionary HistoryDict => _historyDict;
        public Dictionary<string, StepInfo> PushDict => _pushDict;
        public Func<T, PushTemplate> FuncTemplate { get; private set; } = null!;

        public PushBuilder(IServiceBase service, List<T> models, List<Job_TransactionModel> historys, Func<T,PushTemplate> funcTemplate = null!)
        {
            _service = service;
            _models = models;
            _historys = historys;
            FuncTemplate = funcTemplate;
        }

        public async Task<IPushBuilder<T>> GetImportInfoAsync(Func<IPushBuilder<T>, Task<Dictionary<string, StepInfo>>> customParser = null!)
        {
            _historyDict = _historys
                .GroupBy(x => (x.FR_KEY_REFERENCE ?? string.Empty, x.JOB_TRAN_ID ?? string.Empty, x.JOB_TRAN_STATUS_ID ?? string.Empty))
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.JOB_TRAN_DATE).First()!
                );
            if (customParser != null)
            {
                // Chạy hàm tự do của bạn, không cần truyền List<T> gì sất vì nó tự lo hoặc lấy _models
                _pushDict = await customParser(this);
            }
            else
            {
                _pushDict = await _service.GetImportInfoAsync(this);
            }
            return this;
        }

        // --- CÁCH 1: Ủy quyền về Service (Hỗ trợ virtual/override ngầm) ---
        //public async Task<PushBuilder<T>> GetStepInfoAsync()
        //{
        //    _pushDict = await _service.GetStepInfoAsync(_models);
        //    return this;
        //}

        // 2. Overload tự do (nhận vào một Func KHÔNG có tham số đầu vào)
        public async Task<IPushBuilder<T>> GetStepInfoAsync(Func<IPushBuilder<T>, Task<Dictionary<string, StepInfo>>> customParser = null!)
        {
            _historyDict = _historys
                .GroupBy(x => (x.FR_KEY_REFERENCE ?? string.Empty, x.JOB_TRAN_ID ?? string.Empty, x.JOB_TRAN_STATUS_ID ?? string.Empty))
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.JOB_TRAN_DATE).First()!
                );
            if (customParser != null)
            {
                // Chạy hàm tự do của bạn, không cần truyền List<T> gì sất vì nó tự lo hoặc lấy _models
                _pushDict = await customParser(this);
            }
            else
            {
                _pushDict = await _service.GetStepInfoAsync(this);
            }
            return this;
        }
        public async Task<IPushBuilder<T>> SendFidsAsync()
        {
            await _service.SendFidsAsync(this);
            return this;
        }
        public async Task<IPushBuilder<T>> SendZaloAsync()
        {
            //await _service.SendFidsAsync();

            //foreach (var kvp in _stepDict)
            //{
            //    string tranId = kvp.Key;
            //    var info = kvp.Value;

            //    bool isOnlyOneApprover = await JobTranCache.IsOnlyOneApprover(tranId);
            //    // Xử lý logic tiếp theo...
            //}
            return this;
        }
        public async Task<IPushBuilder<T>> SendEmailAsync()
        {
            //await _service.SendFidsAsync();

            //foreach (var kvp in _stepDict)
            //{
            //    string tranId = kvp.Key;
            //    var info = kvp.Value;

            //    bool isOnlyOneApprover = await JobTranCache.IsOnlyOneApprover(tranId);
            //    // Xử lý logic tiếp theo...
            //}
            return this;
        }
        public async Task<IPushBuilder<T>> SendWecomAsync()
        {
            //await _service.SendFidsAsync();

            //foreach (var kvp in _stepDict)
            //{
            //    string tranId = kvp.Key;
            //    var info = kvp.Value;

            //    bool isOnlyOneApprover = await JobTranCache.IsOnlyOneApprover(tranId);
            //    // Xử lý logic tiếp theo...
            //}
            return this;
        }
    }

    public static class PushBuilderExtensions
    {
        public static PushBuilder<T> WithPush<T>(this IServiceBase service, List<T> models, List<Job_TransactionModel> historys, Func<T,PushTemplate> funcTemplate = null!)
            where T : class
        {
            return new PushBuilder<T>(service, models, historys, funcTemplate);
        }
        // Tạo extension method cho Task<PushBuilder<T>>
        public static async Task SendFidsAsync<T>(this Task<IPushBuilder<T>> taskBuilder) where T : class
        {
            // 1. Tự động await cái Task trả về từ GetStepInfoAsync để lấy ra đối tượng PushBuilder thực sự
            var builder = await taskBuilder;

            // 2. Gọi hàm SendFidsAsync bên trong PushBuilder
            await builder.SendFidsAsync();
        }
        // Mở rộng cho SendZaloAsync
        public static async Task SendZaloAsync<T>(this Task<IPushBuilder<T>> taskBuilder) where T : class
        {
            var builder = await taskBuilder;
            await builder.SendZaloAsync();
        }

        // Mở rộng cho SendEmailAsync
        public static async Task SendEmailAsync<T>(this Task<IPushBuilder<T>> taskBuilder) where T : class
        {
            var builder = await taskBuilder;
            await builder.SendEmailAsync();
        }
        public static async Task SendWecomAsync<T>(this Task<IPushBuilder<T>> taskBuilder) where T : class
        {
            var builder = await taskBuilder;
            await builder.SendWecomAsync();
        }

    }
}
