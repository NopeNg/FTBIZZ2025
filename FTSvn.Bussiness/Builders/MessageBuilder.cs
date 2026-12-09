using Azure.Messaging;
using FirebaseAdmin.Messaging;
using Main.Builders;
using Main.Utilities;
using Microsoft.AspNetCore.SignalR.Protocol;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Builders
{
    public class MessageBuilder<T> : IMessageBuilder<T> where T : class
    {
        public IPushBuilder<T> Builder { get; }
        public T Model { get; }
        public object History { get; }
        public object FcmMessage { get; }
        public string Message { get; private set; } = string.Empty;

        public MessageBuilder(IPushBuilder<T> builder, T model, object history, object fcm_message)
        {
            Builder = builder;
            Model = model;
            History = history;
            FcmMessage = fcm_message;
        }

        public string PrepareMessage()
        {
            var message = FcmMessage as Fcm_Message ?? new Fcm_Message();
            string oriMsg = message.FCM_TEMPLATE_CONTENT;
            if (string.IsNullOrWhiteSpace(oriMsg)) return oriMsg;

            // 1. Khai báo FormatTypeMap làm local static dùng ngay trong phạm vi hàm
            static Dictionary<string, string> GetFormatTypeMap() => new(StringComparer.OrdinalIgnoreCase)
            {
                { "dd/MM/yyyy", "date" }, { "HH:mm", "date" }, { "HH:mm:ss", "date" },
                { "dd/MM/yyyy HH:mm", "date" }, { "dd/MM/yyyy HH:mm:ss", "date" },
                { "MM/dd/yyyy", "date" }, { "MM/dd/yyyy HH:mm", "date" }, { "MM/dd/yyyy HH:mm:ss", "date" },
                { "HH:mm, dd/MM/yyyy", "date" },
                { "N0", "number" }, { "N1", "number" }, { "N2", "number" }, { "N3", "number" },
                { "N4", "number" }, { "N5", "number" }, { "N6", "number" }
            };

            // 2. Thuật toán quét token siêu tốc
            static List<string> ExtractTokens(string text)
            {
                var mArray = new List<string>();
                if (string.IsNullOrEmpty(text)) return mArray;

                int startIndex = 0;
                while (startIndex < text.Length)
                {
                    int openIdx = text.IndexOf('[', startIndex);
                    if (openIdx == -1) break;

                    int closeIdx = text.IndexOf(']', openIdx + 1);
                    if (closeIdx == -1) break;

                    string token = text.Substring(openIdx, closeIdx - openIdx + 1);
                    if (!mArray.Contains(token))
                    {
                        mArray.Add(token);
                    }

                    startIndex = closeIdx + 1;
                }
                return mArray;
            }

            List<string> listCol = ExtractTokens(oriMsg);
            if (listCol.Count == 0) return oriMsg;

            Job_TransactionModel? historyModel = null;
            if (History is Job_TransactionModel m)
            {
                historyModel = m;
            }

            // 3. Lấy Metadata đã được cache O(1)
            MetadataModel modelMeta = MetaDataForModel.GetMeta(typeof(T));
            MetadataModel historyMeta = MetaDataForModel.GetMeta(typeof(Job_TransactionModel));
            string modelTableName = string.IsNullOrEmpty(modelMeta.TableName) ? typeof(T).Name : modelMeta.TableName;
            string historyTableName = string.IsNullOrEmpty(historyMeta.TableName) ? "JOB_TRANSACTION" : historyMeta.TableName;

            var replacements = new Dictionary<string, string>(StringComparer.Ordinal);
            var formatMap = GetFormatTypeMap();

            foreach (string col in listCol)
            {
                if (replacements.ContainsKey(col)) continue;

                string inner = col.Trim('[', ']');
                int underscoreIdx = inner.IndexOf('_');
                if (underscoreIdx == -1) continue;

                string tableName = inner.Substring(0, underscoreIdx);
                string rawCol = inner.Substring(underscoreIdx + 1);

                object? val = null;

                // Phân tách rõ ràng theo đúng kiểu dữ liệu gốc để gọi AccessorCache chính xác tuyệt đối
                if (string.Equals(tableName, modelTableName, StringComparison.OrdinalIgnoreCase))
                {
                    if (modelMeta.PropertyMap.TryGetValue(rawCol, out var propExtra))
                    {
                        var getter = AccessorCache.GetGetter<T>(propExtra.Name);
                        val = getter(Model);
                    }
                }
                else if (string.Equals(tableName, historyTableName, StringComparison.OrdinalIgnoreCase) && historyModel != null)
                {
                    if (historyMeta.PropertyMap.TryGetValue(rawCol, out var propExtra))
                    {
                        var getter = AccessorCache.GetGetter<Job_TransactionModel>(propExtra.Name);
                        val = getter(historyModel);
                    }
                }

                if (val != null && val != DBNull.Value)
                {
                    replacements[col] = val.ToString() ?? string.Empty;
                    continue;
                }

                // Xử lý định dạng format date/number nếu có
                bool formatted = false;
                foreach (var kv in formatMap)
                {
                    if (!rawCol.EndsWith("_" + kv.Key, StringComparison.OrdinalIgnoreCase)) continue;

                    string baseCol = rawCol.Substring(0, rawCol.Length - kv.Key.Length - 1);

                    if (string.Equals(tableName, modelTableName, StringComparison.OrdinalIgnoreCase))
                    {
                        if (modelMeta.PropertyMap.TryGetValue(baseCol, out var basePropExtra))
                        {
                            var baseGetter = AccessorCache.GetGetter<T>(basePropExtra.Name);
                            object? baseVal = baseGetter(Model);

                            if (baseVal != null && baseVal != DBNull.Value)
                            {
                                try
                                {
                                    if (kv.Value == "date" && DateTime.TryParse(baseVal.ToString(), out DateTime dt))
                                    {
                                        replacements[col] = dt.ToString(kv.Key);
                                        formatted = true;
                                        break;
                                    }
                                    else if (kv.Value == "number" && decimal.TryParse(baseVal.ToString(), out decimal dec))
                                    {
                                        replacements[col] = string.Format("{0:" + kv.Key + "}", dec);
                                        formatted = true;
                                        break;
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                    else if (string.Equals(tableName, historyTableName, StringComparison.OrdinalIgnoreCase) && historyModel != null)
                    {
                        if (historyMeta.PropertyMap.TryGetValue(baseCol, out var basePropExtra))
                        {
                            var baseGetter = AccessorCache.GetGetter<Job_TransactionModel>(basePropExtra.Name);
                            object? baseVal = baseGetter(historyModel);

                            if (baseVal != null && baseVal != DBNull.Value)
                            {
                                try
                                {
                                    if (kv.Value == "date" && DateTime.TryParse(baseVal.ToString(), out DateTime dt))
                                    {
                                        replacements[col] = dt.ToString(kv.Key);
                                        formatted = true;
                                        break;
                                    }
                                    else if (kv.Value == "number" && decimal.TryParse(baseVal.ToString(), out decimal dec))
                                    {
                                        replacements[col] = string.Format("{0:" + kv.Key + "}", dec);
                                        formatted = true;
                                        break;
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                }

                if (!formatted)
                {
                    replacements[col] = string.Empty;
                }
            }

            // 4. Thay thế toàn bộ 1 lần duy nhất bằng StringBuilder
            var sb = new System.Text.StringBuilder(oriMsg);
            foreach (var pair in replacements)
            {
                sb.Replace(pair.Key, pair.Value);
            }

            return sb.ToString();
        }
        public void BuildMessage()
        {
            Message = PrepareMessage();
        }
    }
    public static class MessageBuilderExtensions
    {
        // Hàm này vừa build message, vừa đóng gói vào Context riêng biệt cho từng luồng lặp
        public static IMessageBuilder<T> BuildPrepareMessage<T>(this IPushBuilder<T> builder, T model, object history, object fcm_message) where T : class
        {
            var msgBuilder = new MessageBuilder<T>(builder, model, history, fcm_message);
            msgBuilder.BuildMessage();
            return msgBuilder;
        }
        public static async Task SendFidAsync<T>(this IMessageBuilder<T> msgBuilder) where T : class
        {
            string messageContent = msgBuilder.Message;

            
        }
    }
}
