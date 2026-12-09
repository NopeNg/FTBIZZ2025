//Dữ liệu danh mục
var DM_SOURCE = [
    { ID: "001", NAME: "Danh sách phòng ban", URL: "/List/PrOrg" },
    { ID: "002", NAME: "Danh sách chức vụ", URL: "/List/Position" },
    { ID: "003", NAME: "Danh sách bảng lương", URL: "/List/GetPayrollType" },
    { ID: "004", NAME: "Danh sách cấp bậc", URL: "/List/Employee_Level" },
    { ID: "005", NAME: "Danh sách sản phẩm", URL: "/List/GetDmItem" },
    { ID: "006", NAME: "Danh sách quốc tịch", URL: "/List/Nationality" },
    { ID: "007", NAME: "Danh sách đơn hàng", URL: "/List/ListMesPo" },
    { ID: "008", NAME: "Danh sách nhân viên", URL: "/List/Employee" },
    { ID: "009", NAME: "Danh sách kế hoạch", URL: "/List/ListMesPoPlan" },
    { ID: "010", NAME: "Danh sách phường xã", URL: "/List/Communes" },
    { ID: "011", NAME: "Danh sách Quận/Phố", URL: "/List/Dm_Districts" },
    { ID: "012", NAME: "Danh sách loại hợp đồng", URL: "/List/ContractType" },
    { ID: "013", NAME: "Danh sách ca làm việc", URL: "/List/GetShift" },
]
//Dữ liệu lấy từ Code (chạy bằng code thì sẽ trả ra nhiều bảng và mục đích tạo bảng này là chỉ lấy bảng mình cần)
var DM_SOURCE_FUNCTION = [
    { ID: "TOTAL_EMPLOYEE", NAME: "TOTAL_EMPLOYEE",MODULE: "HRM_INFO"},
    { ID: "TOTAL_EMPLOYEE_SEX", NAME: "TOTAL_EMPLOYEE_SEX",MODULE: "HRM_INFO"},
    { ID: "TOTAL_CONTRACT", NAME: "TOTAL_CONTRACT",MODULE: "HRM_INFO"},
    { ID: "TOTAL_POSITION", NAME: "TOTAL_POSITION",MODULE: "HRM_INFO"},
    { ID: "TOTAL_EMP_LEVEL", NAME: "TOTAL_EMP_LEVEL",MODULE: "HRM_INFO"},
    { ID: "TOTAL_SUM_SA", NAME: "TOTAL_SUM_SA", MODULE: "HRM_SA", SOURCE_CHART: "SA_SUMMARY"},
    { ID: "TOTAL_SUM_SA_ALL_YEAR", NAME: "TOTAL_SUM_SA_ALL_YEAR", MODULE: "HRM_SA", SOURCE_CHART: "SA_SUMMARY" },
    { ID: "TOTAL_PR_ORGANIZATION", NAME: "TOTAL_PR_ORGANIZATION", MODULE: "HRM_SA", SOURCE_CHART: "SA_SUMMARY" },
    { ID: "TOTAL_SA_BYMONTH", NAME: "TOTAL_SA_BYMONTH", MODULE: "HRM_SA", SOURCE_CHART: "SA_SUMMARY" },
    { ID: "PR_SALARY", NAME: "PR_SALARY", MODULE: "HRM_SA", SOURCE_CHART: "SALARY" },
    //Đánh giá KPI
    { ID: "Classification_Level_All_Month", NAME: "Thống kê điểm đánh giá kpi trong 1 năm", MODULE: "HRM_EVALUATION" },
    //Quản trị sản xuất
    { ID: "Rpt_Mes_Performance_Emp_V3", NAME: "Thống kê dữ liệu từ tổng hợp hiệu suất theo nhân viên", MODULE: "HRM_ADMI" },
    { ID: "Rpt_Mes_Performance_Org_V3", NAME: "Thống kê dữ liệu từ tổng hợp hiệu suất theo phòng ban", MODULE: "HRM_ADMI" },
    { ID: "Rpt_Mes_Performance_Item_Step", NAME: "Thống kê dữ liệu hiệu suất công đoạn cuối", MODULE: "HRM_ADMI" },
    { ID: "Rpt_Mes_Performance_Ship_To", NAME: "Thống kê dữ liệu hiệu suất công đoạn cuối", MODULE: "HRM_ADMI" },
    { ID: "Rpt_Mes_Performance_Order_Detail", NAME: "Hiệu suất chi tiết đơn hàng", MODULE: "HRM_ADMI" },
    { ID: "Rpt_Mes_Performance_Item_Detail", NAME: "Hiệu suất chi tiết mã hàng", MODULE: "HRM_ADMI" },
];
//Dữ liệu Diagram
var DM_SOURCE_DIAGRAM = [
    { ID: "001", NAME: "Danh sách phòng ban", URL: "/List/PrOrg", ID_FIELD: "PR_ORGANIZATION_ID", NAME_FIELD: "PR_ORGANIZATION_NAME", TABLE_NAME: "DM_PR_HR_ORGANIZATION" },
    { ID: "002", NAME: "Danh sách nhân viên", URL: "/List/GetInfoEmployee", ID_FIELD: "EMPLOYEE_ID", NAME_FIELD: "EMPLOYEE_NAME",TABLE_NAME: "HR_EMPLOYEE_INFO_VIEW" },
    { ID: "003", NAME: "Danh sách chức vụ", URL: "/List/Position", ID_FIELD: "POSITION_ID", NAME_FIELD: "POSITION_NAME", TABLE_NAME: "DM_POSITION" },
]