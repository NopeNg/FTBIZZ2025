using Main.Utilities;
using Share.Bridge;
using Share.Constants;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.Json.Serialization;

namespace Share.Auth
{
    public class Result
    {
        /// <summary>
        /// Mã lỗi ID: 0 (thàng công), khác 0 là lỗi thất bại
        /// </summary>
        [JsonPropertyName("Id")]
        public int Id { get; set; } = 0;
        [JsonPropertyName("IsSuccess")]
        public bool IsSuccess => Id == 0;
        [JsonPropertyName("Msg")]
        public string Msg { get; set; } = string.Empty;
        [JsonPropertyName("Data")]
        public dynamic Data { get; set; } = string.Empty;
        /// <summary>
        /// IsSuccess: thành công true, thất bại là false
        /// </summary>
        
        public Result() {}
        public Result(int id, string msg)
        {
            Id = id;
            Msg = msg;
        }
        public Result(int id, string msg, dynamic data)
        {
            Id = id;
            Msg = msg;
            Data = data;
        }
        public Result(Exception ex)
        {
            if (ex.Data.Contains("code") && int.TryParse(ex.Data["code"]?.ToString(), out int numericValue))
            {
                Id = numericValue;
            }
            else
            {
                Id = 1;
            }
            if (!string.IsNullOrEmpty(ex.Message) &&
                (ex.Message.StartsWith("MSG_") || ex.Message.StartsWith("ERR_") || ex.Message.StartsWith("SYS_")))
            {
                Msg = AppBridge.TranslateSys(ex.Message, SysErrors.GetDefaultMessage(ex.Message));
            }
            else
            {
                Msg = ex.Message;
            }
            if(ex.Data.Count > 0)
            {
                Data = ex.Data;
            }
            //if (ex.Data.Contains("data"))
            //{
            //    Data = ex.Data["data"]!;
            //}
        }
        public Result(WebException wex)
        {
            Id = 1;
            Msg = wex.Message;
        }
    }
}
