using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Dtos
{
    public class StepApproval
    {
        public int Step_Id { get; set; } //Bước duyệt hiện tại
        public string Step_Employee_Id { get; set; } = string.Empty; //Người duyệt hiện tại
        public string Status_Id { get; set; } = string.Empty; // Trạng thái hiện tại
        public int Next_Step_Id { get; set; } //Bước duyệt kế tiếp
        public string Next_Employee_Id { get; set; } = string.Empty; // Người duyệt kế tiếp
        public string Next_Status_Id { get; set; } = string.Empty; // Trạng thái kế tiếp
        public string Employee_Id_Approved { get; set; } = string.Empty; //Người duyệt mặc định
    }
}
