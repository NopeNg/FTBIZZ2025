using System;
using System.Data;
using System.Collections.Generic;
namespace FTSvn.Bussiness.Service.JobTran
{
    public class Job_Tran_Group //: ObjectBase
    {
        //Chấm công
        public static string CHECKIN = "CHECKIN";
        //Tài sản
        public static string ASSET = "ASSET";
        //Đánh gia
        public static string EVALUATION = "EVALUATION";
        // Nhóm nhân sự
        public static string HR_INFO = "HR_INFO";
        //Nhóm công việc, dự án
        public static string JOB = "JOB";
        //Nhóm đất đai
        public static string LAND = "LAND";
        //Nhóm chế độ
        public static string LEAVE = "LEAVE";
        //Nhóm chế độ theo ngày - theo buổi
        public static string LEAVE_ABOUT = "LEAVE_ABOUT";
        //Nhóm chế độ theo giờ
        public static string LEAVE_HOURS = "LEAVE_HOURS";
        //Nhóm chế độ ưu tiên
        public static string LEAVE_PRIORITY = "LEAVE_PRIORITY";
        
        //Nhóm Tăng ca
        public static string OVERTIME = "OVERTIME";
        //Nhóm Tuyển dụng
        public static string RECRUITMENT = "RECRUITMENT";
        //Nhóm Đào tạo
        public static string HR_TRAINING = "HR_TRAINING";
        //Nhóm Đề xuất
        public static string REQUEST = "REQUEST";
        //Nhóm Lương
        public static string SALARY = "SALARY";
        //Nhóm đăng ký xe
        public static string VEHICLE = "VEHICLE";
        //Update thông tin NS
        public static string HR_INFO_TEMP = "HR_INFO_TEMP";
        //Đăng kí công tác
        public static string HR_TRAVEL_BUSSINESS = "HR_TRAVEL_BUSSINESS";
        //Nhóm hợp đồng CRM
        public static string CRM_CONTRACT = "CRM_CONTRACT";
        //nhóm tin tức
        public static string NEWS = "NEWS";
        //nhóm tài liệu
        public static string DOCUMENTS = "DOCUMENTS";
        //nhóm Time Sheet
        public static string TIMESHEET = "TIMESHEET";
        //Nhóm Hải Quan Vạn Gia
        public static string DEPARTMENT = "DEPARTMENT";
        //Nhóm Đề thi
        public static string QS_TEST = "QS_TEST";
        //Nhóm quản lý văn phòng
        public static string OFM = "OFM";
        //Sản lượng
        public static string MES = "MES";
        //Ưu tiên
        public static string PRIORITY = "PRIORITY";
        /*-----------| Số hóa sổ sách Digital |-----------*/
        public static string DG = "DG";
        /*-----------| Quy trình - Thủ tục |-----------*/
        public static string WORKFLOW = "WORKFLOW";

        public static string FACTORY = "FACTORY";
        // đề nghị nội bộ
        public static string INTERNAL_REQUEST = "INTERNAL_REQUEST";

        //public static DataTable Load(FTSMain ftsMain)
        //{
        //    DataTable dt = new DataTable();
        //    dt.TableName = "JOB_TRAN_GROUP";
        //    dt.Columns.Add("JOB_TRAN_GROUP_ID", typeof(String));
        //    dt.Columns.Add("JOB_TRAN_GROUP_NAME", typeof(String));

        //    dt.Rows.Add(CHECKIN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CHECKIN, "Nhóm chấm công"));
        //    dt.Rows.Add(ASSET, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASSET, "Nhóm tài sản"));
        //    dt.Rows.Add(EVALUATION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION, "Nhóm đánh giá"));
        //    dt.Rows.Add(HR_INFO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_INFO, "Nhóm nhân sự"));
        //    dt.Rows.Add(JOB, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + JOB, "Nhóm công việc, dự án"));
        //    dt.Rows.Add(LAND, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + LAND, "Nhóm đất đai"));
        //    dt.Rows.Add(LEAVE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + LEAVE, "Nhóm chế độ"));
        //    dt.Rows.Add(LEAVE_ABOUT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + LEAVE_ABOUT, "Nhóm chế độ theo ngày"));
        //    dt.Rows.Add(LEAVE_HOURS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + LEAVE_HOURS, "Nhóm chế độ theo giờ"));
        //    dt.Rows.Add(LEAVE_PRIORITY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + LEAVE_PRIORITY, "Nhóm chế độ ưu tiên"));
            
        //    dt.Rows.Add(OVERTIME, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OVERTIME, "Nhóm tăng ca"));
        //    dt.Rows.Add(RECRUITMENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + RECRUITMENT, "Nhóm tuyển dụng"));
        //    dt.Rows.Add(HR_TRAINING, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_TRAINING, "Nhóm đào tạo"));
        //    dt.Rows.Add(REQUEST, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REQUEST, "Nhóm Đề xuất"));
        //    dt.Rows.Add(SALARY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + SALARY, "Nhóm lương"));
        //    dt.Rows.Add(VEHICLE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + VEHICLE, "Nhóm xe"));
        //    dt.Rows.Add(HR_INFO_TEMP, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_INFO_TEMP, "Update thông tin NS"));
        //    dt.Rows.Add(HR_TRAVEL_BUSSINESS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_TRAVEL_BUSSINESS, "Đăng kí học tập công tác"));
        //    dt.Rows.Add(CRM_CONTRACT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CRM_CONTRACT, "Nhóm hợp đồng khách hàng"));
        //    dt.Rows.Add(NEWS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + NEWS, "Nhóm tin tức"));
        //    dt.Rows.Add(DOCUMENTS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DOCUMENTS, "Nhóm tài liệu"));
        //    dt.Rows.Add(TIMESHEET, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TIMESHEET, "Nhóm TimeSheet"));
        //    dt.Rows.Add(DEPARTMENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DEPARTMENT, "Nhóm Hải Quan Vạn Gia"));
        //    dt.Rows.Add(QS_TEST, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + QS_TEST, "Nhóm Đề thi,câu hỏi"));
        //    dt.Rows.Add(OFM, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OFM, "Nhóm Quản lý văn phòng"));
        //    dt.Rows.Add(DG, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG, "Số hóa sổ sách - tài liệu"));
        //    dt.Rows.Add(MES, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MES, "Nhóm sản lượng"));
        //    dt.Rows.Add(WORKFLOW, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + WORKFLOW, "Quy trình - Thủ tục"));
        //    dt.Rows.Add(FACTORY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + FACTORY, "Nhóm sản xuất"));
        //    dt.Rows.Add(INTERNAL_REQUEST, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + INTERNAL_REQUEST, "Nhóm yêu cầu nội bộ"));
        //    dt.Rows.Add(PRIORITY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + PRIORITY, "Nhóm ưu tiên"));

        //    dt.AcceptChanges();
        //    dt.PrimaryKey = new DataColumn[] { dt.Columns["JOB_TRAN_GROUP_ID"] };
        //    return dt;
        //}

        //public Job_Tran_Group(FTSMain ftsmain)
        //    : base(ftsmain, "JOB_TRAN_GROUP")
        //{
        //    this.LoadData();
        //    this.LoadFields();
        //}

        //public Job_Tran_Group(FTSMain ftsmain, bool isempty)
        //    : base(ftsmain, "JOB_TRAN_GROUP")
        //{
        //    if (!isempty)
        //    {
        //        this.LoadData();
        //    }
        //    this.LoadFields();
        //}

        //public override void LoadFields()
        //{
        //    this.FieldCollection = new List<FieldInfo>();
        //    this.FieldCollection.Add(this.FTSMain.FieldManager.CreateFieldInfo(this.TableName, "JOB_TRAN_GROUP_ID", DbType.String, true));
        //    this.FieldCollection.Add(this.FTSMain.FieldManager.CreateFieldInfo(this.TableName, "JOB_TRAN_GROUP_NAME", DbType.String, false));
        //    this.FieldCollection.Add(this.FTSMain.FieldManager.CreateFieldInfo(this.TableName, "ORGANIZATION_ID", DbType.String, false));
        //    this.FieldCollection.Add(this.FTSMain.FieldManager.CreateFieldInfo(this.TableName, "ACTIVE", DbType.Boolean, false));
        //    this.FieldCollection.Add(this.FTSMain.FieldManager.CreateFieldInfo(this.TableName, "USER_ID", DbType.String, false));
        //}
    }
}
