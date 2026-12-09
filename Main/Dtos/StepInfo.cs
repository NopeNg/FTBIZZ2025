using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Dtos
{
    public class StepInfo
    {
        public int? Step_Id { get; set; }
        public List<string> Recipient { get; set; } = new();
        // Các cờ cấu hình kênh gửi thông báo
        public bool Is_Zalo { get; set; }
        public bool Is_Send_Email { get; set; }
        public bool Is_Send_FCM { get; set; }
        public bool Is_Wecom { get; set; }
    }
}
