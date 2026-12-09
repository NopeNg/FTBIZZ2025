using System;
using System.Data;

namespace Share.Constants
{
    public static class Dm_Job_Tran
    {

        ///************************************
        ///*KHI TẠO MÃ KHÔNG ĐƯỢC QUÁ 20 KÍ TỰ*
        ///*NẾU KHÔNG SẼ BỊ LÔI KHI LƯU       *
        ///************************************
        /// <returns></returns>

        //Chấm công, check in-out
        public const string CHECK_IN_OUT_MAP = "CHECK_IN_OUT_MAP";
        public const string CHECK_IN_OUT_MAP_V2 = "CHECK_IN_OUT_MAP_V2";
        //Bổ sung giờ chấm
        public const string EDIT_CHECK_IN_OUT = "EDIT_CHECK_IN_OUT";
        public const string REG_CHECK_IN_OUT = "REG_CHECK_IN_OUT"; //Khai báo bổ sung in out cho nhân viên cấp cao 

        //Yc bổ sung giờ chấm lỗi
        public const string HR_REQUEST_ERR = "HR_REQUEST_ERR";
        public const string REQUEST_ERR_FORGOT = "REQUEST_ERR_FORGOT";
        public const string REQUEST_ERR_TECH = "REQUEST_ERR_TECH";
        public const string REQUEST_ERR_MONTH = "REQUEST_ERR_MONTH";
        //Yc nghỉ đột xuất trong bảng bổ sung giờ chấm lỗi
        public const string HR_UNEXPECTED_LEAVE = "HR_UNEXPECTED_LEAVE";
        public const string HR_WORK_ONLINE = "HR_WORK_ONLINE";
        //template mail login
        public static string TEMP_INFO_LOGIN_KEY = "TEMP_INFO_LOGIN_KEY";
        //template email feedback user
        public static string TEMP_FEEDBACK_LOGIN = "TEMP_FEEDBACK_LOGIN";
        //template email hủy kích hoạt
        public static string TEMP_DEL_ACTIVE = "TEMP_DEL_ACTIVE";

        // Mẫu ký hợp đồng
        public const string HR_CONTRACT = "HR_CONTRACT";
        public const string HR_CONTRACT_APPENDIX = "HR_CONTRACT_APPENDIX";
        //Ký đơn nghỉ việc
        public const string HR_EMPLOYEE_STATUS = "HR_EMPLOYEE_STATUS";

        //Tài sản
        public static string HR_ASSET_RQ = "HR_ASSET_RQ";
        public static string HR_ASSET_WARRANTY = "HR_ASSET_WARRANTY";
        public static string HR_ASSET_INVENTORY = "HR_ASSET_INVENTORY";
        public static string HR_ASSET_INVENTORY_REPORT = "HR_ASSET_INVENTORY_REPORT";
        public static string HR_ASSET_INV_RQ = "HR_ASSET_INV_RQ";
        public static string HR_ASSET_ROTATION = "HR_ASSET_ROTATION";
        public static string HR_ASSET_REPAIR = "HR_ASSET_REPAIR";
        public static string ASM_ASSET_INSPECTION = "ASM_ASSET_INSPECTION"; // kiểm định tài sản


        public static string HR_ASSETS_DETAIL = "HR_ASSETS_DETAIL";
        public static string ASM_MAINTENANCE_LOG = "ASM_MAINTENANCE_LOG";
        public static string AS_ASSET_DEP_INFO = "AS_ASSET_DEP_INFO";

        public static string ASM_MAINTAIN_PLAN = "ASM_MAINTAIN_PLAN";
        //tài sản luân chuyển
        public static string ASM_RO_TYPE_ALLOC = "ASM_RO_TYPE_ALLOC";
        public static string ASM_RO_TYPE_TRANS = "ASM_RO_TYPE_TRANS";
        public static string ASM_RO_TYPE_P_LIQ = "ASM_RO_TYPE_P_LIQ";
        public static string ASM_RO_TYPE_LIQ = "ASM_RO_TYPE_LIQ";
        public static string ASM_RO_TYPE_BORROW = "ASM_RO_TYPE_BORROW";
        public static string ASM_RO_TYPE_RETURN = "ASM_RO_TYPE_RETURN";
        public static string ASM_RO_TYPE_BUY = "ASM_RO_TYPE_BUY";
        public static string ASM_RO_TYPE_STUS = "ASM_RO_TYPE_STUS";
        public static string TECH_INSPECT_ASSETS = "TECH_INSPECT_ASSETS";
        public static string ASM_ASSETS_BORROW = "ASM_ASSETS_BORROW";
        public static string ASM_REQUEST_PURCHASE = "ASM_REQUEST_PURCHASE";

        //báo cáo sự cố
        public static string ASM_MT_CRASH_REPORT = "ASM_MT_CRASH_REPORT";
        /*-----------| Kế hoạch đánh giá,thực hiện đánh giá |-----------*/
        public static string EVALUATION = "EVALUATION"; //đánh giá hết hạn hợp đồng, đánh giá galaxy
        public static string EVALUATION_WORK = "EVALUATION_WORK"; //Đánh giá hết hạn thử việc
        public static string EVALUATION_YEAR = "EVALUATION_YEAR"; //Đánh giá cuối năm
        public static string CONTRACT_EVALUATION = "CONTRACT_EVALUATION"; //Đánh giá HĐLĐ sắp hết hạn visaho
        public static string CONTRACT_EVA_NEW = "CONTRACT_EVA_NEW"; //Đánh giá HĐLĐ sắp hết hạn sumi
        public static string EVALUATION_BY_SETUP = "EVALUATION_BY_SETUP"; //Mẫu in đánh giá theo cài đặt nhân viên sumiriko 
        public const string EVALUATION_KPI = "EVALUATION_KPI"; //Đánh giá KPI theo nhân viên
        public const string EVALUATION_KAIZEN = "EVALUATION_KAIZEN"; //Đánh giá sáng kiến Kaizen
        public const string EVALUATION_KPI_ORG = "EVALUATION_KPI_ORG"; //Đánh giá KPI theo đơn vị
        public const string ASK_TRAN = "ASK_TRAN";
        public const string EVALUATION_PROFILE = "EVALUATION_PROFILE"; //đánh giá hồ sơ nhân sự
        public const string MBO_STAFF_PLAN = "MBO_STAFF_PLAN"; //đánh giá kế hoạch MBO cá nhân
        public const string MBO_STAFF_REPORT = "MBO_STAFF_REPORT"; //đánh giá báo cáo MBO cá nhân
        public const string MBO_COMPANY = "MBO_COMPANY"; //đánh giá MBO cá nhân
        public const string RQ_SUBMMISSION = "RQ_SUBMMISSION";
        public const string EVALUATION_PLAN = "EVALUATION_PLAN"; //Kế hoạch đánh giá của tập đoàn
        public const string EVALUATION_PLAN_ORG = "EVALUATION_PLAN_ORG"; //Kế hoạch đánh giá nội bộ các phòng ban tập đoàn
        public const string EVALUATION_PRO = "EVALUATION_PRO";//Biên bản đánh giá 
        public const string REPORT_PROTOCOL = "REPORT_PROTOCOL";//Báo cáo Biên bản đánh giá 
        public const string EVALUATION_CANDIDATE = "EVALUATION_CANDIDATE"; //Đánh giá ứng viên
        public const string EVALUATION_VIOLATION = "EVALUATION_VIOLATION";// Đánh giá vi phạm
        //Nhân sự
        public const string HR_EMPLOYEE_INFO = "HR_EMPLOYEE_INFO";
        public const string HR_EM_UPDATE_INFO = "HR_EM_UPDATE_INFO";
        public const string HR_EM_STATUS_OFF = "HR_EM_STATUS_OFF";

        /*-----------| Điều chuyển phòng ban, chức vụ |-----------*/
        public const string HR_TRANSFER = "HR_TRANSFER"; //Điều chuyển phòng ban khác
        public const string HR_TRANSFER_INTERNAL = "HR_TRANSFER_INTERNAL"; //Điều chuyển nội bộ phòng ban

        /*-----------| Danh mục dự án, công việc, nhiệm vụ PROJECT - JOB - TASK |-----------*/
        public const string HRM_JOB = "HRM_JOB";
        public const string DM_PROJECT = "DM_PROJECT";
        public const string TASK_ASSIGN = "TASK_ASSIGN"; /* Phân công công việc - task */
        public const string TASK_ASSIGN_DETAIL = "TASK_ASSIGN_DETAIL"; /* Chi tiết báo cáo tiến độ */

        //Land, tài sản đất đai
        public static string LAND_ASSET = "LAND_ASSET"; // tài sản khu đất
        public static string LAND_FILES = "LAND_FILES"; // hồ sơ khu đất

        /*--------------------| Chế độ |--------------------*/
        public const string EMPLOYEE_LEAVE = "EMPLOYEE_LEAVE"; /* Đơn chế độ mặc định */
        public const string EMPLOYEE_LEAVE_ADAY = "EMPLOYEE_LEAVE_ADAY"; /* Đơn chế độ a ngày < n ngày, tách quy trình duyệt. */
        public const string EMPLOYEE_LEAVE_NDAY = "EMPLOYEE_LEAVE_NDAY"; /* Đơn chế độ n ngày trở lên - tách quy trình duyệt với đơn ít nhất n ngày */
        public const string EMPLOYEE_LEAVE_NEW = "EMPLOYEE_LEAVE_NEW"; /* Đơn chế độ theo giờ mặc định */
        public const string EMP_LEAVE_NEW_HOUR = "EMP_LEAVE_NEW_HOUR"; /* Đơn chế độ theo giờ nếu >= mốc giờ quy định sẽ đổi sang line duyệt này*/
        public const string EMPLOYEE_LEAVE_V2 = "EMPLOYEE_LEAVE_V2";
        public const string EMPLOYEE_PRIORITY = "EMPLOYEE_PRIORITY"; //Chế độ ưu tiên
        public const string HR_EMPLOYEE_TLE = "HR_EMPLOYEE_TLE"; // Đi muộn về sớm
        //Tăng ca
        public const string CLAIM_OT = "CLAIM_OT"; // yc tăng ca GTV
        public const string HR_PLAN_OVERTIME = "HR_PLAN_OVERTIME"; // Kế hoạch tăng ca GLX
        public const string HR_HOLIDAY_OVERTIME = "HR_HOLIDAY_OVERTIME"; // Kế hoạch tăng ca cho ngày nghỉ, ngày lễ
        public const string HR_INCURRED_OVERTIME = "HR_INCURRED_OVERTIME"; // Phát sinh tăng ca cho sumiriko Hà Nam
        public const string WORKDAY_OVERTIME_A = "WORKDAY_OVERTIME_A"; //Tăng ca ngày thường trên A tiếng (3 tiếng cho DBG) 

        public const string OVERTIME_NEW_V1 = "OVERTIME_NEW_V1"; // Kế hoạch tăng ca PLC
        public const string OT_NEW_V1_DETAIL = "OT_NEW_V1_DETAIL"; // Chi tiết tăng ca PLC
        public const string HR_PLAN_OVERTIME_V2 = "HR_PLAN_OVERTIME_V2"; // Kế hoạch tăng ca KEN
        public const string OT_PLAN = "OT_PLAN"; // Kế hoạch tăng ca JUSDA
        public const string OT_REAL = "OT_REAL"; // Thực tế tăng ca JUSDA
        public const string OT_PLAN_ORG = "OT_PLAN_ORG"; // Đăng ký làm thêm giờ theo phòng PLC 2023
        public const string OT_REAL_ORG = "OT_REAL_ORG"; // Xác nhận làm thêm giờ theo phòng PLC 2023

        //Đổi ca làm việc
        public const string SWITCH_SHIFT_PLAN = "SWITCH_SHIFT_PLAN"; //Cá nhân tự đăng ký
        public const string SWITCH_SHIFT_PLAN_V2 = "SWITCH_SHIFT_PLAN_V2"; //Cấp trên đăng ký

        //Tuyển dụng
        public static string REC_CANDIDATE = "REC_CANDIDATE";
        public static string REC_JOB_DESCRIPTION = "REC_JOB_DESCRIPTION";
        public static string REC_JOB_YEAR = "REC_JOB_YEAR";
        public static string REC_JOB_UNEXPECTED = "REC_JOB_UNEXPECTED";
        public static string REC_DETERMINATION = "REC_DETERMINATION";
        public static string HR_RECRUITMENT_JOB = "HR_RECRUITMENT_JOB";
        //Đào tạo
        public const string TRAINING_DOCUMENT = "TRAINING_DOCUMENT"; //Tài liệu đào tạo
        public const string EDIT_TRAINING_DOC = "EDIT_TRAINING_DOC"; //Tài liệu cần soạn thảo
        public const string TRAINING_EMPLOYEE = "TRAINING_EMPLOYEE"; //Tài liệu cần soạn thảo
        public const string TRAINING_COURSE = "TRAINING_COURSE"; //Tài liệu cần soạn thảo
        public const string TRAINING_CONFIRM = "TRAINING_CONFIRM"; //Không rõ nghiệp vụ gì đang khái cứng bên Job_Tran_Message (hưng bùi làm)
        public const string TRAINING_NEED = "TRAINING_NEED"; //Nhu cầu đào tạo

        //Đề xuất
        public const string JOB_REQUEST = "JOB_REQUEST";
        public const string REQUEST_PAYMENT = "REQUEST_PAYMENT";
        public const string REQUEST_ADVANCE = "REQUEST_ADVANCE";

        //Duyệt lương
        public static string PR_SALARY = "PR_SALARY";
        public static string PR_SALARY_ADVANCE = "PR_SALARY_ADVANCE";
        public static string PR_PAYROLL = "PR_PAYROLL"; /* duyệt lương trên web PLC */
        //Đăng ký xe
        public static string HR_VM_MAIL_RESPOND = "HR_VM_MAIL_RESPOND";//Mail phản hồi duyệt xe
        public static string HR_VM_REGISTER = "HR_VM_REGISTER"; //đăng ký xin xe
        public static string HR_VM_REGISTER_IN = "HR_VM_REGISTER_IN"; //đăng ký xin xe nội tỉnh
        public static string HR_VM_REGISTER_V2 = "HR_VM_REGISTER_V2"; //đăng ký xin xe

        //Update Thông tin nhân viên
        public static string HR_INFO_TEMP_NEW = "HR_INFO_TEMP_NEW";//Mail phản hồi duyệt xe
        //Đăng kí học tập công tác
        public const string HR_TRAVEL_BUSSINESS = "HR_TRAVEL_BUSSINESS";
        public const string HR_BS_TRAVEL_A = "HR_BS_TRAVEL_A"; /* Đăng ký đơn đi công tác có đặt vé máy bay hoặc khách sạn */
        public const string HR_BS_TRAVEL_B = "HR_BS_TRAVEL_B"; /* Đăng ký đơn đi công tác không đặt vé máy bay, khách sạn */
        //
        public static string CRM_CONTRACT_CHECK = "CRM_CONTRACT_CHECK";
        //Yêu cầu tuyển dụng theo phòng ban
        public static string REC_REQUEST_ORG = "REC_REQUEST_ORG";
        //tin tức
        public const string NEWS_CHECK = "NEWS_CHECK";
        //Tài liệu
        public const string OFM_DOCUMENT = "OFM_DOCUMENT";
        public const string OFM_DOC = "OFM_DOC";
        //Time_Sheet
        public const string TIMESHEET_DETAIL = "TIMESHEET_DETAIL";
        //Hải quan vạn gia
        public const string DEDUCTION_SLIP = "DEDUCTION_SLIP";//PHIẾU TRỪ LÙI
        public const string CONTSHIP = "CONTSHIP";
        public const string SUPERVION = "SUPERVION";
        //Đề thi 
        public const string QS_TEST = "QS_TEST";

        //Quản lý văn phòng
        public const string MEETING_ROOM = "MEETING_ROOM"; //quản lý đăng ký phòng họp
        public static string MEETING_ROOM_DETAIL = "MEETING_ROOM_DETAIL"; /* Chi tiết lịch họp theo khung giờ */
        public static string MEETING_ROOM_NOTE = "MEETING_ROOM_NOTE"; /* ý kiến đóng góp, câu hỏi, ghi chú */
        public const string MEETING_ROOM_SERVICE = "MEETING_ROOM_SERVICE"; /*quản lý đăng ký phòng họp có dịch vụ */
        //Quản lý văn bản
        public const string DOCUMENT_MANAGEMENT = "DOCUMENT_MANAGEMENT";
        //Khách MES
        public const string MES_BARCODE = "MES_BARCODE";
        public const string MES_BOM = "MES_BOM";
        public const string EMPLOYEE_BARCODE = "EMPLOYEE_BARCODE";
        //Khách HIS
        public const string HIS_RATE = "HIS_RATE";
        //Đồng phục SUMIRIKO
        public const string UNIFORM = "UNIFORM";
        //Khách HAYAKAWA
        public const string PLAN_OT_ITEM = "PLAN_OT_ITEM";

        //ĐĂng ký cơm
        public const string MEAL_CUSTOMER = "MEAL_CUSTOMER";

        //Đăng ký phòng
        public const string OFM_TRAN_BOOKING = "OFM_TRAN_BOOKING";
        //Tạo VOTE
        public const string HR_VOTE_CREATE = "HR_VOTE_CREATE";
        //Quản lý cho khách ra vào công ty
        public const string OFM_WORK_INFOR = "OFM_WORK_INFOR";
        //Feedback
        public const string HR_FEEDBACK = "HR_FEEDBACK";
        //Nước sạch hà nội
        public const string PR_SA_PAYROLL = "PR_SA_PAYROLL";

        /*-----------| Số hóa sổ sách Digital |-----------*/
        public const string DG_PLAN_SOURCE = "DG_PLAN_SOURCE"; /* Kế hoạch tạo nguồn */
        public const string DG_PLAN_IM_EXPORT = "DG_PLAN_IM_EXPORT"; /* Kế hoạch nhập xuất hàng hóa */
        public const string DG_PLAN_IMPORT = "DG_PLAN_IMPORT"; /* Kế hoạch - phương án nhập */
        public const string DG_PLAN_IMPORT_TO = "DG_PLAN_IMPORT_TO"; /* Kế hoạch - phương án nhập hàng tuyến ống */

        public const string DG_PLAN_IMPORT_DO = "DG_PLAN_IMPORT_DO"; /* Kế hoạch - phương án nhập hàng: tuyến cảng - đường thủy - DO */
        public const string DG_PLAN_IMPORT_FO = "DG_PLAN_IMPORT_FO"; /* Kế hoạch - phương án nhập hàng: tuyến cảng - đường thủy - FO */
        public const string DG_EXPORT_ITEM = "DG_EXPORT_ITEM"; /*Xuất hàng hóa*/
        public const string DG_EXPORT_ITEM_FO = "DG_EXPORT_ITEM_FO"; /*Xuất hàng hóa*/
        public const string DG_IMPORT_BOOK = "DG_IMPORT_BOOK"; /*Sổ vận hành*/
        public const string DG_EXPORT_BOOK = "DG_EXPORT_BOOK"; /*Sổ vận hành xuất*/

        public const string DG_PLAN_IMPORT_E100 = "DG_PLAN_IMPORT_E100"; /*Phương án nhập hàng E100*/

        public const string DG_TANK_TRANS = "DG_TANK_TRANS"; /*Diễn biến bể*/

        public const string DG_TANK_TRANS1 = "DG_TANK_TRANS"; /*Diễn biến bể*/
        public const string DG_TANK_TRANS2 = "DG_TANK_TRANS"; /*Diễn biến bể*/
        public const string DG_TANK_TRANS3 = "DG_TANK_TRANS"; /*Diễn biến bể*/

        public const string HRM_WIN = "HRM_WIN"; /*Ủy quyền các chức năng trên win theo quyền user được quỷ quyền*/

        public const string PLAN_STATIONERY = "PLAN_STATIONERY"; /*Định nức văn phòng phẩm cho ban*/
        public const string TRAN_STATIONERY = "TRAN_STATIONERY"; /*Đăng ký nhận văn phòng phẩm cho phòng ban*/

        /*-----------| xử lý vi phạm kỷ luật |-----------*/
        public const string DISCIPLINARY_TREAT = "DISCIPLINARY_TREAT"; /*Biên bản vi phạm kỷ luật*/
        public const string STATEMENT_INCIDENT = "STATEMENT_INCIDENT"; /*Bản tường trình*/
        public const string SELF_CRITICISM = "SELF_CRITICISM"; /*Bản kiểm điểm cá nhân*/
        public const string MINUTES_MEETING = "MINUTES_MEETING"; /*Bản kiểm điểm cá nhân*/
        public const string MEETING_INVITATION = "MEETING_INVITATION"; /*Thông báo mời họp*/
        public const string DISCIPLINARY_ACTION = "DISCIPLINARY_ACTION"; /*Quyết định xử lý kỷ luật*/

        public const string DISCIPLINARY_REWARD = "DISCIPLINARY_REWARD"; /*Biên bản vi phạm kỷ luật*/
        public const string MEETING_REWARD = "MEETING_REWARD"; /*Biên bản vi phạm kỷ luật*/

        public const string MAINTENANCE_TICKET = "MAINTENANCE_TICKET"; /*Phiếu bảo dưỡng năm*/
        public const string TICKET_PLAN = "TICKET_PLAN"; /*Phiếu bảo dưỡng năm*/
        public const string ASM_BUY_MATERIAL = "ASM_BUY_MATERIAL"; /*Phiếu bảo dưỡng năm*/

        /*-----------| Số hóa sổ giao ca |-----------*/
        public const string DG_SHIFT_HANDOVER = "DG_SHIFT_HANDOVER"; /*Ban chỉ huy đội bảo vệ*/
        public const string DG_HANDOVER_H101 = "DG_HANDOVER_H101"; /*Ban chỉ huy đội bảo vệ*/
        /*-----------| Mâu tin nhắn Quy trình - Thủ tục |-----------*/
        public const string JOB_TRAN_REQUEST = "JOB_TRAN_REQUEST";

        public const string HR_LEAVE_PLAN = "HR_LEAVE_PLAN";
        public const string HR_EDIT_LEAVE_PLAN = "HR_EDIT_LEAVE_PLAN";

        // Xử lý văn bản đến và đi 
        public const string IN_DOCUMENT = "IN_DOCUMENT";
        public const string OUT_DOCUMENT = "OUT_DOCUMENT";
        public const string DOC_SIGNATURE = "DOC_SIGNATURE";

        //Xử lsy thông tin
        public const string CANDIDATES_POSITION = "CANDIDATES_POSITION";
        public const string CANDIDATES_OFFICIAL = "CANDIDATES_OFFICIAL";

        public const string DISPATCH_ORDER = "DISPATCH_ORDER";

        //Đề nghị nội bộ
        public const string WELFARE_REQUEST = "WELFARE_REQUEST";
        public const string CARD_RENEW = "CARD_RENEW";
        public const string PREG_CONFIRM = "PREG_CONFIRM";
        public const string TEST_RESULT = "TEST_RESULT";
        public const string TRAINING_YEAR = "TRAINING_YEAR";
        //

        //Đăng ký cho nhân viên ra ngoài
        public const string EMP_OUT = "EMP_OUT";

        //Đăng ký thuê đội sửa chữa ở ngoài
        public const string REPARIR_OUTSOURCE = "REPARIR_OUTSOURCE";

        //public static DataTable Load(FTSMain ftsMain)
        //{
        //    DataTable dt = new DataTable();
        //    dt.TableName = "DM_JOB_TRAN";
        //    dt.Columns.Add("JOB_TRAN_ID", typeof(String));
        //    dt.Columns.Add("JOB_TRAN_NAME", typeof(String));
        //    dt.Columns.Add("JOB_TRAN_GROUP_ID", typeof(String));

        //    dt.Rows.Add(DEDUCTION_SLIP, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DEDUCTION_SLIP, "Phiếu trừ lùi"), Job_Tran_Group.DEPARTMENT);
        //    dt.Rows.Add(CONTSHIP, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CONTSHIP, "Mẫu in sang cont chuyển tàu"), Job_Tran_Group.DEPARTMENT);
        //    dt.Rows.Add(SUPERVION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + SUPERVION, "Mẫu in Xuất/hồi"), Job_Tran_Group.DEPARTMENT);

        //    dt.Rows.Add(CHECK_IN_OUT_MAP, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CHECK_IN_OUT_MAP, "Chấm công"), Job_Tran_Group.CHECKIN);
        //    dt.Rows.Add(EDIT_CHECK_IN_OUT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EDIT_CHECK_IN_OUT, "Bổ sung"), Job_Tran_Group.CHECKIN);
        //    dt.Rows.Add(REG_CHECK_IN_OUT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REG_CHECK_IN_OUT, "Bổ sung cho NV cấp cao - không cần đăng ký, duyệt"), Job_Tran_Group.CHECKIN);
        //    dt.Rows.Add(HR_REQUEST_ERR, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_REQUEST_ERR, "Bổ sung giờ chấm lỗi"), Job_Tran_Group.CHECKIN);
        //    dt.Rows.Add(REQUEST_ERR_FORGOT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REQUEST_ERR_FORGOT, "Bổ sung chấm công do quên chấm công"), Job_Tran_Group.CHECKIN);
        //    dt.Rows.Add(REQUEST_ERR_TECH, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REQUEST_ERR_TECH, "Bổ sung chấm công do lỗi kĩ thuật"), Job_Tran_Group.CHECKIN);
        //    dt.Rows.Add(REQUEST_ERR_MONTH, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REQUEST_ERR_MONTH, "Bổ sung dữ liệu chấm công cuối tháng"), Job_Tran_Group.CHECKIN);

        //    dt.Rows.Add(HR_UNEXPECTED_LEAVE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_UNEXPECTED_LEAVE, "Yêu cầu nghỉ đột xuất"), Job_Tran_Group.CHECKIN);
        //    dt.Rows.Add(CHECK_IN_OUT_MAP_V2, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CHECK_IN_OUT_MAP_V2, "Chấm công V2"), Job_Tran_Group.CHECKIN);
        //    dt.Rows.Add(HR_WORK_ONLINE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_WORK_ONLINE, "Đăng ký làm việc online"), Job_Tran_Group.CHECKIN);

        //    dt.Rows.Add(TEMP_INFO_LOGIN_KEY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TEMP_INFO_LOGIN_KEY, "Mẫu gửi thông tin key thiết bị"), Job_Tran_Group.HR_INFO);
        //    dt.Rows.Add(TEMP_FEEDBACK_LOGIN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TEMP_FEEDBACK_LOGIN, "Mẫu phản hồi kích hoạt tài khoản"), Job_Tran_Group.HR_INFO);
        //    dt.Rows.Add(TEMP_DEL_ACTIVE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TEMP_DEL_ACTIVE, "Mẫu phản hồi hủy tài khoản"), Job_Tran_Group.HR_INFO);
        //    dt.Rows.Add(HRM_WIN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HRM_WIN, "Ủy quyền nghiệp vụ trên win"), Job_Tran_Group.HR_INFO);
        //    /*-----------| Mục phụ lục HĐLĐ |-----------*/
        //    dt.Rows.Add(HR_CONTRACT_APPENDIX, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_CONTRACT_APPENDIX, "Phụ lục hợp đồng"), Job_Tran_Group.HR_INFO);

        //    dt.Rows.Add(HR_ASSET_RQ, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_ASSET_RQ, "Tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(HR_ASSET_WARRANTY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_ASSET_WARRANTY, "Bảo hành tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(HR_ASSET_INVENTORY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_ASSET_INVENTORY, "Kiểm kê tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(HR_ASSET_INVENTORY_REPORT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_ASSET_INVENTORY_REPORT, "Biên bản kiểm kê tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(HR_ASSET_INV_RQ, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_ASSET_INV_RQ, "Biên bản kiểm kê"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(HR_ASSETS_DETAIL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_ASSETS_DETAIL, "Chi tiết tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_MAINTENANCE_LOG, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_MAINTENANCE_LOG, "Chi tiết bảo dưỡng log"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(HR_ASSET_ROTATION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_ASSET_ROTATION, "Luân chuyển tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(HR_ASSET_REPAIR, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_ASSET_REPAIR, "Sửa chữa tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_ASSET_INSPECTION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_ASSET_INSPECTION, "Kiểm định tài sản"), Job_Tran_Group.ASSET);


        //    dt.Rows.Add(ASM_RO_TYPE_ALLOC, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_RO_TYPE_ALLOC, "Cấp phát Tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_RO_TYPE_TRANS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_RO_TYPE_TRANS, "Luân chuyển Tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_RO_TYPE_P_LIQ, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_RO_TYPE_P_LIQ, "Thu hồi tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_RO_TYPE_LIQ, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_RO_TYPE_LIQ, "Thanh lý Tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_RO_TYPE_BORROW, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_RO_TYPE_BORROW, "Mượn Tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_ASSETS_BORROW, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_ASSETS_BORROW, "Mang tài sản ra/vào nhà máy"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_RO_TYPE_RETURN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_RO_TYPE_RETURN, "Trả Tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_RO_TYPE_STUS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_RO_TYPE_STUS, "Thay đổi Tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(AS_ASSET_DEP_INFO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + AS_ASSET_DEP_INFO, "Quản lý nguyên giá"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_RO_TYPE_BUY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_RO_TYPE_BUY, "Mua tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(TECH_INSPECT_ASSETS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TECH_INSPECT_ASSETS, "Kiểm tra tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_MAINTAIN_PLAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_MAINTAIN_PLAN, "Kế hoạch BD năm"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(MAINTENANCE_TICKET, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MAINTENANCE_TICKET, "Phiếu bảo trì tài sản"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(TICKET_PLAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TICKET_PLAN, "Kế hoạch bảo dưỡng năm"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_BUY_MATERIAL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_BUY_MATERIAL, "Mua sắm vật tư"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(REPARIR_OUTSOURCE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REPARIR_OUTSOURCE, "Phiếu đăng ký thuê đội sửa chữa ngoài"), Job_Tran_Group.ASSET);
        //    dt.Rows.Add(ASM_REQUEST_PURCHASE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_REQUEST_PURCHASE, "Yêu cầu đặt hàng"), Job_Tran_Group.ASSET);

        //    dt.Rows.Add(ASM_MT_CRASH_REPORT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASM_MT_CRASH_REPORT, "Báo cáo sự cố"), Job_Tran_Group.ASSET);

        //    /*-----------| Mục đánh giá |-----------*/
        //    dt.Rows.Add(EVALUATION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION, "Đánh giá"), Job_Tran_Group.EVALUATION); /* Mã đánh giá KPI GLX và 1 số khách cũ  */
        //    dt.Rows.Add(EVALUATION_WORK, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_WORK, "Đánh giá hết hạn thử việc"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_YEAR, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_YEAR, "Đánh giá cuối năm"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(CONTRACT_EVALUATION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CONTRACT_EVALUATION, "Đánh giá HĐLĐ sắp hết hạn"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(CONTRACT_EVA_NEW, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CONTRACT_EVA_NEW, "Đánh giá hết hạn HĐLĐ SM"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_BY_SETUP, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_BY_SETUP, "Mẫu in đánh giá nhân viên SM"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_KPI, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_KPI, "Đánh giá KPI"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_KAIZEN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_KAIZEN, "Đánh giá sáng kiến Kaizen "), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(ASK_TRAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + ASK_TRAN, "Đánh giá ASK"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_PROFILE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_PROFILE, "Đánh giá hồ sơ nhân sự"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(MBO_STAFF_PLAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MBO_STAFF_PLAN, "Đánh giá kế hoạch MBO cá nhân"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(MBO_STAFF_REPORT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MBO_STAFF_REPORT, "Đánh giá báo cáo MBO cá nhân"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(MBO_COMPANY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MBO_COMPANY, "Đánh giá MBO công ty"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(RQ_SUBMMISSION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + RQ_SUBMMISSION, "Khởi tạo tờ trình"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_PLAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_PLAN, "Kế hoạch đánh giá của tập đoàn quy định"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_PLAN_ORG, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_PLAN_ORG, "Kế hoạch tự đánh giá nội bộ phòng ban"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_KPI_ORG, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_KPI_ORG, "Đánh giá KPI phòng ban"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_PRO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_PRO, "Biên bản đánh giá"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_CANDIDATE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_CANDIDATE, "Đánh giá ứng viên"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(REPORT_PROTOCOL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REPORT_PROTOCOL, "Báo cáo biên bản đánh giá"), Job_Tran_Group.EVALUATION);
        //    dt.Rows.Add(EVALUATION_VIOLATION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EVALUATION_VIOLATION, "Đánh giá vi phạm"), Job_Tran_Group.EVALUATION);

        //    dt.Rows.Add(HR_EMPLOYEE_INFO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_EMPLOYEE_INFO, "Hồ sơ nhân sự"), Job_Tran_Group.HR_INFO);
        //    dt.Rows.Add(HR_EM_UPDATE_INFO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_EM_UPDATE_INFO, "Update thông tin cá nhân"), Job_Tran_Group.HR_INFO);
        //    dt.Rows.Add(HR_EM_STATUS_OFF, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_EM_STATUS_OFF, "Đăng ký xin nghỉ"), Job_Tran_Group.HR_INFO);
        //    /*-----------| Điều chuyển phòng ban, chức vụ |-----------*/
        //    dt.Rows.Add(HR_TRANSFER, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_TRANSFER, "Điều chuyển phòng ban khác"), Job_Tran_Group.HR_INFO);
        //    dt.Rows.Add(HR_TRANSFER_INTERNAL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_TRANSFER_INTERNAL, "Điều chuyển nội bộ phòng"), Job_Tran_Group.HR_INFO);

        //    /*-----------| Danh mục dự án, công việc, nhiệm vụ PROJECT - JOB - TASK |-----------*/
        //    dt.Rows.Add(HRM_JOB, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HRM_JOB, "Dự án"), Job_Tran_Group.JOB);
        //    dt.Rows.Add(DM_PROJECT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DM_PROJECT, "Danh sách dự án"), Job_Tran_Group.JOB);
        //    dt.Rows.Add(TASK_ASSIGN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TASK_ASSIGN, "Phân công công việc"), Job_Tran_Group.JOB);
        //    dt.Rows.Add(TASK_ASSIGN_DETAIL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TASK_ASSIGN_DETAIL, "Báo cáo tiếng độ công việc"), Job_Tran_Group.JOB);

        //    dt.Rows.Add(LAND_ASSET, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + LAND_ASSET, "Tài sản khu đất"), Job_Tran_Group.LAND);
        //    dt.Rows.Add(LAND_FILES, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + LAND_FILES, "Hồ sơ đất đai"), Job_Tran_Group.LAND);

        //    /*----------------------| Đăng ký chế độ Leave |---------------------*/
        //    dt.Rows.Add(EMPLOYEE_LEAVE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMPLOYEE_LEAVE, "Chế độ"), Job_Tran_Group.LEAVE_ABOUT);
        //    dt.Rows.Add(EMPLOYEE_LEAVE_ADAY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMPLOYEE_LEAVE_ADAY, "Chế độ từ a ngày < n ngày"), Job_Tran_Group.LEAVE_ABOUT);
        //    dt.Rows.Add(EMPLOYEE_LEAVE_NDAY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMPLOYEE_LEAVE_NDAY, "Chế độ từ n ngày trở đi"), Job_Tran_Group.LEAVE_ABOUT);
        //    dt.Rows.Add(EMPLOYEE_LEAVE_V2, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMPLOYEE_LEAVE_V2, "Chế độ V2"), Job_Tran_Group.LEAVE);
        //    dt.Rows.Add(EMPLOYEE_LEAVE_NEW, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMPLOYEE_LEAVE_NEW, "Chế độ theo giờ mặc định"), Job_Tran_Group.LEAVE_HOURS);
        //    dt.Rows.Add(EMP_LEAVE_NEW_HOUR, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMP_LEAVE_NEW_HOUR, "Chế độ theo số giờ line 2"), Job_Tran_Group.LEAVE_HOURS);
        //    dt.Rows.Add(EMP_OUT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMP_OUT, "Đăng ký nhân viên ra ngoài trong giờ"), Job_Tran_Group.LEAVE);
        //    dt.Rows.Add(EMPLOYEE_PRIORITY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMPLOYEE_PRIORITY, "Chế độ ưu tiên"), Job_Tran_Group.LEAVE_PRIORITY);
        //    dt.Rows.Add(HR_EMPLOYEE_TLE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_EMPLOYEE_TLE, "Đi muộn về sớm"), Job_Tran_Group.LEAVE);

        //    /*----------------------| Đăng ký OT,  |---------------------*/
        //    dt.Rows.Add(CLAIM_OT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CLAIM_OT, "Yêu cầu tăng ca GTV"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(HR_PLAN_OVERTIME, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_PLAN_OVERTIME, "Đăng ký tăng ca kế hoạch"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(WORKDAY_OVERTIME_A, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + WORKDAY_OVERTIME_A, "Đăng ký tăng ca từ số giờ A"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(HR_HOLIDAY_OVERTIME, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_HOLIDAY_OVERTIME, "Đăng ký tăng ca ngày nghỉ, lễ"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(HR_INCURRED_OVERTIME, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_INCURRED_OVERTIME, "Đăng ký tăng ca phát sinh"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(OVERTIME_NEW_V1, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OVERTIME_NEW_V1, "Kế hoạch tăng ca V1"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(OT_NEW_V1_DETAIL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OT_NEW_V1_DETAIL, "Xác nhận tăng ca V1"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(HR_PLAN_OVERTIME_V2, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_PLAN_OVERTIME_V2, "Yêu cầu tăng ca V2"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(OT_PLAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OT_PLAN, "Kế hoạch tăng ca"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(OT_REAL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OT_REAL, "Thực tế tăng ca"), Job_Tran_Group.OVERTIME);
        //    dt.Rows.Add(OT_PLAN_ORG, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OT_PLAN_ORG, "Đăng ký làm thêm giờ theo phòng"), Job_Tran_Group.OVERTIME); /* đăng ký làm thêm giờ PLC 2023 */
        //    dt.Rows.Add(OT_REAL_ORG, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OT_REAL_ORG, "Xác nhận làm thêm giờ theo phòng"), Job_Tran_Group.OVERTIME); /* Xác nhận làm thêm giờ PLC 2023 */

        //    /* Tuyển dụng */
        //    dt.Rows.Add(REC_CANDIDATE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REC_CANDIDATE, "Tuyển dụng"), Job_Tran_Group.RECRUITMENT);
        //    dt.Rows.Add(REC_JOB_DESCRIPTION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REC_JOB_DESCRIPTION, "Mô tả công việc"), Job_Tran_Group.RECRUITMENT);
        //    dt.Rows.Add(REC_JOB_YEAR, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REC_JOB_YEAR, "Tuyển dụng theo năm"), Job_Tran_Group.RECRUITMENT);
        //    dt.Rows.Add(REC_JOB_UNEXPECTED, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REC_JOB_UNEXPECTED, "Tuyển dụng đột xuất"), Job_Tran_Group.RECRUITMENT);
        //    dt.Rows.Add(REC_DETERMINATION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REC_DETERMINATION, "Định biên nhân sự"), Job_Tran_Group.RECRUITMENT);
        //    dt.Rows.Add(HR_RECRUITMENT_JOB, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_RECRUITMENT_JOB, "Đợt tuyển dụng"), Job_Tran_Group.RECRUITMENT);
        //    dt.Rows.Add(CANDIDATES_POSITION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CANDIDATES_POSITION, "Thông tin tuyển dụng"), Job_Tran_Group.RECRUITMENT);
        //    dt.Rows.Add(CANDIDATES_OFFICIAL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CANDIDATES_OFFICIAL, "Chuyển đổi ứng viên lên chính thức"), Job_Tran_Group.RECRUITMENT);
        //    /* Đào tạo */
        //    dt.Rows.Add(TRAINING_DOCUMENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TRAINING_DOCUMENT, "Tài liệu đào tạo"), Job_Tran_Group.HR_TRAINING);
        //    dt.Rows.Add(EDIT_TRAINING_DOC, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EDIT_TRAINING_DOC, "Tài liệu cần soạn thảo"), Job_Tran_Group.HR_TRAINING);
        //    dt.Rows.Add(TRAINING_EMPLOYEE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TRAINING_EMPLOYEE, "Danh sách nhân viên training"), Job_Tran_Group.HR_TRAINING);
        //    dt.Rows.Add(TRAINING_COURSE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TRAINING_COURSE, "Danh sách lớp training"), Job_Tran_Group.HR_TRAINING);
        //    dt.Rows.Add(TRAINING_YEAR, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TRAINING_YEAR, "Ký kế hoạch đào tạo năm"), Job_Tran_Group.HR_TRAINING);
        //    dt.Rows.Add(TRAINING_NEED, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TRAINING_NEED, "Nhu cầu đào tạo"), Job_Tran_Group.HR_TRAINING);
        //    /* Đề thi */
        //    dt.Rows.Add(QS_TEST, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + QS_TEST, "Danh sách đề thi"), Job_Tran_Group.QS_TEST);

        //    dt.Rows.Add(JOB_REQUEST, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + JOB_REQUEST, "Đề xuất"), Job_Tran_Group.REQUEST);

        //    dt.Rows.Add(PR_SALARY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + PR_SALARY, "Duyệt lương"), Job_Tran_Group.SALARY);
        //    dt.Rows.Add(PR_SALARY_ADVANCE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + PR_SALARY_ADVANCE, "Tạm ứng lương"), Job_Tran_Group.SALARY);
        //    /* Duyệt lương PLC */
        //    dt.Rows.Add(PR_PAYROLL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + PR_PAYROLL, "Duyệt lương"), Job_Tran_Group.SALARY);

        //    dt.Rows.Add(HR_VM_MAIL_RESPOND, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_VM_MAIL_RESPOND, "Mail phản hồi duyệt xe"), Job_Tran_Group.VEHICLE);
        //    dt.Rows.Add(HR_VM_REGISTER, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_VM_REGISTER, "đăng ký xin xe"), Job_Tran_Group.VEHICLE);
        //    dt.Rows.Add(HR_VM_REGISTER_IN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_VM_REGISTER_IN, "đăng ký xin xe nội tỉnh"), Job_Tran_Group.VEHICLE);
        //    dt.Rows.Add(HR_VM_REGISTER_V2, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_VM_REGISTER_V2, "đăng ký xin xe V2"), Job_Tran_Group.VEHICLE);

        //    dt.Rows.Add(HR_INFO_TEMP_NEW, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_INFO_TEMP_NEW, "Update thông tin nhân viên"), Job_Tran_Group.HR_INFO_TEMP);
        //    dt.Rows.Add(HR_TRAVEL_BUSSINESS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_TRAVEL_BUSSINESS, "Đăng kí học tập, công tác"), Job_Tran_Group.HR_TRAVEL_BUSSINESS);
        //    /* Đăng ký công tác - Yadea 2024 */
        //    dt.Rows.Add(HR_BS_TRAVEL_A, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_BS_TRAVEL_A, "Đăng kí công tác có đặt máy bay, khách sạn"), Job_Tran_Group.HR_TRAVEL_BUSSINESS);
        //    dt.Rows.Add(HR_BS_TRAVEL_B, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_BS_TRAVEL_B, "Đăng kí công tác không đặt máy bay, khách sạn"), Job_Tran_Group.HR_TRAVEL_BUSSINESS);

        //    dt.Rows.Add(CRM_CONTRACT_CHECK, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CRM_CONTRACT_CHECK, "Mail kiểm tra hợp đồng khách hàng hết hạn"), Job_Tran_Group.CRM_CONTRACT);

        //    dt.Rows.Add(REC_REQUEST_ORG, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REC_REQUEST_ORG, "Yêu cầu tuyển dụng theo phòng ban"), Job_Tran_Group.RECRUITMENT);

        //    dt.Rows.Add(NEWS_CHECK, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + NEWS_CHECK, "Thông báo tin tức"), Job_Tran_Group.NEWS);

        //    dt.Rows.Add(OFM_DOCUMENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OFM_DOCUMENT, "Thông báo upload tài liệu"), Job_Tran_Group.DOCUMENTS);
        //    dt.Rows.Add(DOCUMENT_MANAGEMENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DOCUMENT_MANAGEMENT, "Quản lý tài liệu"), Job_Tran_Group.DOCUMENTS);
        //    dt.Rows.Add(OFM_DOC, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OFM_DOC, "Thông báo upload tài liệu New"), Job_Tran_Group.DOCUMENTS);

        //    dt.Rows.Add(TIMESHEET_DETAIL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TIMESHEET_DETAIL, "Báo cáo đi khách hàng"), Job_Tran_Group.TIMESHEET);

        //    dt.Rows.Add(REQUEST_ADVANCE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REQUEST_ADVANCE, "Đề xuất tạm ứng"), Job_Tran_Group.REQUEST);
        //    dt.Rows.Add(REQUEST_PAYMENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + REQUEST_PAYMENT, "Đề xuất thanh toán"), Job_Tran_Group.REQUEST);
        //    //Đăng ký phòng họp
        //    dt.Rows.Add(MEETING_ROOM, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MEETING_ROOM, "Đăng ký phòng họp"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(MEETING_ROOM_SERVICE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MEETING_ROOM_SERVICE, "Đăng ký phòng họp có dịch vụ"), Job_Tran_Group.OFM);
        //    //MES
        //    dt.Rows.Add(MES_BARCODE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MES_BARCODE, "Bar code kế hoạch"), Job_Tran_Group.MES);
        //    dt.Rows.Add(EMPLOYEE_BARCODE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + EMPLOYEE_BARCODE, "Bar code kế hoạch"), Job_Tran_Group.HR_INFO);
        //    dt.Rows.Add(MES_BOM, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MES_BOM, "Bom hàng"), Job_Tran_Group.MES);
        //    //Khách VJM
        //    dt.Rows.Add(HIS_RATE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HIS_RATE, "Đánh giá % bác sĩ"), Job_Tran_Group.HR_INFO);
        //    //Khách HAYAKAWA
        //    dt.Rows.Add(PLAN_OT_ITEM, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + PLAN_OT_ITEM, "Kế hoạch tăng ca sản phẩm"), Job_Tran_Group.OVERTIME);

        //    //Đề xuất đổi ca làm việc
        //    dt.Rows.Add(SWITCH_SHIFT_PLAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + SWITCH_SHIFT_PLAN, "Đề xuất đổi ca làm"), Job_Tran_Group.TIMESHEET);
        //    dt.Rows.Add(SWITCH_SHIFT_PLAN_V2, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + SWITCH_SHIFT_PLAN_V2, "Quản lý đổi ca làm cho cấp dưới"), Job_Tran_Group.TIMESHEET);

        //    //UNIFORM
        //    dt.Rows.Add(UNIFORM, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + UNIFORM, "Quản lý đồng phục"), Job_Tran_Group.HR_INFO);

        //    dt.Rows.Add(MEAL_CUSTOMER, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MEAL_CUSTOMER, "Đăng ký ăn cho khách"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(PLAN_STATIONERY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + PLAN_STATIONERY, "ĐỊNH MỨC VĂN PHÒNG PHẨM"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(TRAN_STATIONERY, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TRAN_STATIONERY, "CẤP PHÁT VĂN PHÒNG PHẨM"), Job_Tran_Group.OFM);
        //    /*-----------| xử lý vi phạm kỷ luật |-----------*/
        //    dt.Rows.Add(DISCIPLINARY_TREAT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DISCIPLINARY_TREAT, "BIÊN BẢN VI PHẠM"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(STATEMENT_INCIDENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + STATEMENT_INCIDENT, "BẢN TƯỜNG TRÌNH"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(SELF_CRITICISM, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + SELF_CRITICISM, "BẢN KIỂM ĐIỂM CÁ NHÂN"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(MINUTES_MEETING, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MINUTES_MEETING, "BIÊN BẢN HỌP"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(MEETING_INVITATION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MEETING_INVITATION, "Thông báo mời họp kỷ luật"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(DISCIPLINARY_ACTION, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DISCIPLINARY_ACTION, "Quyết định xử lý kỷ luật lao động"), Job_Tran_Group.OFM);

        //    dt.Rows.Add(MEETING_REWARD, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + MEETING_REWARD, "Thông báo mời họp khen thưởng "), Job_Tran_Group.OFM);
        //    dt.Rows.Add(DISCIPLINARY_REWARD, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DISCIPLINARY_REWARD, "Quyết định khen thưởng lao động"), Job_Tran_Group.OFM);

        //    //đặt phòng 
        //    dt.Rows.Add(OFM_TRAN_BOOKING, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OFM_TRAN_BOOKING, "Đăng ký phòng cho khách"), Job_Tran_Group.OFM);
        //    //tạo vote 
        //    dt.Rows.Add(HR_VOTE_CREATE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_VOTE_CREATE, "Tạo vote cho nhân viên"), Job_Tran_Group.OFM);
        //    //Quản lý khách ra vào công ty
        //    dt.Rows.Add(OFM_WORK_INFOR, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OFM_WORK_INFOR, "Quản lý khách ra vào công ty"), Job_Tran_Group.OFM);
        //    /*-----------| Số hóa sổ sách Digital |-----------*/
        //    dt.Rows.Add(DG_PLAN_SOURCE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_PLAN_SOURCE, "Kế hoạch tạo nguồn"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_PLAN_IM_EXPORT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_PLAN_IM_EXPORT, "Kế hoạch nhập xuất hàng hóa"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_PLAN_IMPORT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_PLAN_IMPORT, "Phương án nhập hàng"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_PLAN_IMPORT_TO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_PLAN_IMPORT_TO, "Phương án nhập hàng tuyến ống"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_PLAN_IMPORT_DO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_PLAN_IMPORT_DO, "Phương án nhập hàng dầu DO"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_PLAN_IMPORT_FO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_PLAN_IMPORT_FO, "Phương án nhập hàng dầu FO"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_EXPORT_ITEM, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_EXPORT_ITEM, "Xuất hàng hóa"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_EXPORT_ITEM_FO, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_EXPORT_ITEM_FO, "Xuất hàng hóa FO"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_IMPORT_BOOK, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_IMPORT_BOOK, "Sổ vận hành nhập"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_EXPORT_BOOK, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_EXPORT_BOOK, "Sổ vận hành xuất"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_TANK_TRANS, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_TANK_TRANS, "Diễn biến bể"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_PLAN_IMPORT_E100, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_PLAN_IMPORT_E100, "Phương án nhập hàng E100"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_SHIFT_HANDOVER, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_SHIFT_HANDOVER, "Sổ giao ca"), Job_Tran_Group.DG);
        //    dt.Rows.Add(DG_HANDOVER_H101, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DG_HANDOVER_H101, "Sổ giao ca H101"), Job_Tran_Group.DG);

        //    dt.Rows.Add(HR_FEEDBACK, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_FEEDBACK, "Phản hồi,ý kiến"), Job_Tran_Group.HR_INFO);
        //    /*-----------| Số hóa sổ giao ca |-----------*/
        //    dt.Rows.Add(JOB_TRAN_REQUEST, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + JOB_TRAN_REQUEST, "Quy trình - Thủ tục"), Job_Tran_Group.WORKFLOW);

        //    /*-----------| Sản lượng sản xuất |-----------*/
        //    dt.Rows.Add(PR_SA_PAYROLL, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + PR_SA_PAYROLL, "Sản lượng thực tế"), Job_Tran_Group.FACTORY);
        //    // Kế hoạch nghỉ phép năm
        //    dt.Rows.Add(HR_LEAVE_PLAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_LEAVE_PLAN, "Kế hoạch nghỉ phép năm"), Job_Tran_Group.LEAVE);
        //    dt.Rows.Add(HR_EDIT_LEAVE_PLAN, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + HR_EDIT_LEAVE_PLAN, "Đổi kế hoạch nghỉ phép năm"), Job_Tran_Group.LEAVE);

        //    // Xử lý văn bản đến và đi 
        //    dt.Rows.Add(IN_DOCUMENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + IN_DOCUMENT, "Văn bản đến"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(OUT_DOCUMENT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + OUT_DOCUMENT, "Văn bản đi"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(DOC_SIGNATURE, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DOC_SIGNATURE, "Trình ký văn bản"), Job_Tran_Group.OFM);
        //    dt.Rows.Add(DISPATCH_ORDER, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + DISPATCH_ORDER, "Thông tin điều động"), Job_Tran_Group.ASSET);
        //    // Đề nghị nội bộ
        //    dt.Rows.Add(WELFARE_REQUEST, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + WELFARE_REQUEST, "Thanh toán phúc lợi"), Job_Tran_Group.INTERNAL_REQUEST);
        //    dt.Rows.Add(CARD_RENEW, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + CARD_RENEW, "Cấp lại thẻ nhân viên"), Job_Tran_Group.INTERNAL_REQUEST);
        //    dt.Rows.Add(PREG_CONFIRM, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + PREG_CONFIRM, "Xác nhận mang thai"), Job_Tran_Group.INTERNAL_REQUEST);
        //    dt.Rows.Add(TEST_RESULT, ftsMain.ResourceManager.GetValue(dt.TableName + "_" + TEST_RESULT, "Đề thi"), Job_Tran_Group.OFM);

        //    dt.AcceptChanges();
        //    dt.PrimaryKey = new DataColumn[] { dt.Columns["JOB_TRAN_ID"] };
        //    return dt;
        //}

    }
}
