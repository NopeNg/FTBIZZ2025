using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Dtos
{
    public class FrKey_Step
    {
        public int STEP_ID { get; set; }
        public string STEP_EMPLOYEE_ID { get; set; } = string.Empty;
        public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        public int IS_OVER_STEP { get; set; }
        public int IS_DEFAUT { get; set; }
        public int IS_AUTHORIZED { get; set; }
        public string STATUS_AUTHORIZED { get; set; } = string.Empty;
        /// <summary>
        /// ACTIVE: Cột này không phải kích hoạt, mà dùng riêng cho phần đánh giá => mang ý nghĩa người quyết định điểm số cuối
        /// </summary>
        public int ACTIVE { get; set; }
        public int IS_REQUIRE { get; set; }
        public int IS_SEND_EMAIL { get; set; }
        public int IS_SEND_FCM { get; set; }
        public int IS_ZALO { get; set; }
        public int IS_WECOM { get; set; }
        public string LIST_EMAIL_CC { get; set; } = string.Empty;
        public int IS_ATTACH_FILE { get; set; }

        [JsonIgnore]
        public bool IsHideName { get; set; } = true;
        public string STEP_EMPLOYEE_NAME { get; set; } = string.Empty;
        public bool ShouldSerializeSTEP_EMPLOYEE_NAME()
        {
            return !IsHideName;
        }
    }
}
