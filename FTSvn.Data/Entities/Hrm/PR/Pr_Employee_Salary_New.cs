using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.PR
{
    [Table("PR_EMPLOYEE_SALARY_NEW")]
    public class Pr_Employee_Salary_New
    {
        [Key] /* primary key giả lập */
        public Guid PR_KEY { get; set; }

        /* 4 cột primary key trong database: EMPLOYEE_ID, DAY_START, DAY_END, TIMEKEEPING_TYPE */
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public DateTime DAY_START { get; set; }
        public DateTime DAY_END { get; set; }
        public string TIMEKEEPING_TYPE { get; set; } = string.Empty;

        public string TIME_WORK_TYPE_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID_ADD { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string PR_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public string EMPLOYEE_LEVEL_ID { get; set; } = string.Empty;
        public string CONTRACT_TYPE_ID { get; set; } = string.Empty;
        public short IS_HDCT { get; set; }
        public short IS_LOCK { get; set; }
        public short IS_TOTAL { get; set; }
        public int COUNT_ROW { get; set; }
        public short INDEX_ROW_EM { get; set; }

        public decimal AUTO_SA_GROSS { get; set; }
        public decimal AUTO_SA_NET { get; set; }
        public decimal AUTO_SA_TOTAL_REDUCE { get; set; }
        public decimal AUTO_SA_ACTUALLY_RECEIVE { get; set; }
        public decimal AUTO_SA_TAXABLE_INCOME { get; set; }
        public decimal AUTO_SA_PAY_TAX { get; set; }
        public decimal AUTO_SA_INSURANCE { get; set; }
        public decimal AUTO_REDUCE_SI_PE { get; set; }
        public decimal AUTO_REDUCE_HI_PE { get; set; }
        public decimal AUTO_REDUCE_UI_PE { get; set; }
        public decimal AUTO_REDUCE_BH_PE { get; set; }
        public decimal AUTO_REDUCE_SI_CO { get; set; }
        public decimal AUTO_REDUCE_HI_CO { get; set; }
        public decimal AUTO_REDUCE_UI_CO { get; set; }
        public decimal AUTO_REDUCE_BH_CO { get; set; }
        public decimal AUTO_REDUCE_FEE_PE { get; set; }
        public decimal AUTO_REDUCE_FEE_CO { get; set; }
        public decimal AUTO_GTNPT { get; set; }

        // S_A1 - S_A9, S_B1 - S_B9
        public decimal S_A1 { get; set; }
        public decimal S_A2 { get; set; }
        public decimal S_A3 { get; set; }
        public decimal S_A4 { get; set; }
        public decimal S_A5 { get; set; }
        public decimal S_A6 { get; set; }
        public decimal S_A7 { get; set; }
        public decimal S_A8 { get; set; }
        public decimal S_A9 { get; set; }
        public decimal S_B1 { get; set; }
        public decimal S_B2 { get; set; }
        public decimal S_B3 { get; set; }
        public decimal S_B4 { get; set; }
        public decimal S_B5 { get; set; }
        public decimal S_B6 { get; set; }
        public decimal S_B7 { get; set; }
        public decimal S_B8 { get; set; }
        public decimal S_B9 { get; set; }

        public short IS_PAID_INS { get; set; }
        public short IS_SALARY_NET { get; set; }

        // COPY_A1 - COPY_E9 (money)
        public decimal COPY_A1 { get; set; }
        public decimal COPY_A2 { get; set; }
        public decimal COPY_A3 { get; set; }
        public decimal COPY_A4 { get; set; }
        public decimal COPY_A5 { get; set; }
        public decimal COPY_A6 { get; set; }
        public decimal COPY_A7 { get; set; }
        public decimal COPY_A8 { get; set; }
        public decimal COPY_A9 { get; set; }
        public decimal COPY_B1 { get; set; }
        public decimal COPY_B2 { get; set; }
        public decimal COPY_B3 { get; set; }
        public decimal COPY_B4 { get; set; }
        public decimal COPY_B5 { get; set; }
        public decimal COPY_B6 { get; set; }
        public decimal COPY_B7 { get; set; }
        public decimal COPY_B8 { get; set; }
        public decimal COPY_B9 { get; set; }
        public decimal COPY_C1 { get; set; }
        public decimal COPY_C2 { get; set; }
        public decimal COPY_C3 { get; set; }
        public decimal COPY_C4 { get; set; }
        public decimal COPY_C5 { get; set; }
        public decimal COPY_C6 { get; set; }
        public decimal COPY_C7 { get; set; }
        public decimal COPY_C8 { get; set; }
        public decimal COPY_C9 { get; set; }
        public decimal COPY_D1 { get; set; }
        public decimal COPY_D2 { get; set; }
        public decimal COPY_D3 { get; set; }
        public decimal COPY_D4 { get; set; }
        public decimal COPY_D5 { get; set; }
        public decimal COPY_D6 { get; set; }
        public decimal COPY_D7 { get; set; }
        public decimal COPY_D8 { get; set; }
        public decimal COPY_D9 { get; set; }
        public decimal COPY_E1 { get; set; }
        public decimal COPY_E2 { get; set; }
        public decimal COPY_E3 { get; set; }
        public decimal COPY_E4 { get; set; }
        public decimal COPY_E5 { get; set; }
        public decimal COPY_E6 { get; set; }
        public decimal COPY_E7 { get; set; }
        public decimal COPY_E8 { get; set; }
        public decimal COPY_E9 { get; set; }

        // COPY_TX_A1 - A9 (nvarchar(100))
        public string COPY_TX_A1 { get; set; } = string.Empty;
        public string COPY_TX_A2 { get; set; } = string.Empty;
        public string COPY_TX_A3 { get; set; } = string.Empty;
        public string COPY_TX_A4 { get; set; } = string.Empty;
        public string COPY_TX_A5 { get; set; } = string.Empty;
        public string COPY_TX_A6 { get; set; } = string.Empty;
        public string COPY_TX_A7 { get; set; } = string.Empty;
        public string COPY_TX_A8 { get; set; } = string.Empty;
        public string COPY_TX_A9 { get; set; } = string.Empty;

        // COPY_DT_A1 - A9 (smalldatetime NULL)
        public DateTime? COPY_DT_A1 { get; set; }
        public DateTime? COPY_DT_A2 { get; set; }
        public DateTime? COPY_DT_A3 { get; set; }
        public DateTime? COPY_DT_A4 { get; set; }
        public DateTime? COPY_DT_A5 { get; set; }
        public DateTime? COPY_DT_A6 { get; set; }
        public DateTime? COPY_DT_A7 { get; set; }
        public DateTime? COPY_DT_A8 { get; set; }
        public DateTime? COPY_DT_A9 { get; set; }

        // COPY_CK_A1 - A9 (smallint)
        public short COPY_CK_A1 { get; set; }
        public short COPY_CK_A2 { get; set; }
        public short COPY_CK_A3 { get; set; }
        public short COPY_CK_A4 { get; set; }
        public short COPY_CK_A5 { get; set; }
        public short COPY_CK_A6 { get; set; }
        public short COPY_CK_A7 { get; set; }
        public short COPY_CK_A8 { get; set; }
        public short COPY_CK_A9 { get; set; }

        // LEAVE_A1 - A9, B1 - B9 (money)
        public decimal LEAVE_A1 { get; set; }
        public decimal LEAVE_A2 { get; set; }
        public decimal LEAVE_A3 { get; set; }
        public decimal LEAVE_A4 { get; set; }
        public decimal LEAVE_A5 { get; set; }
        public decimal LEAVE_A6 { get; set; }
        public decimal LEAVE_A7 { get; set; }
        public decimal LEAVE_A8 { get; set; }
        public decimal LEAVE_A9 { get; set; }
        public decimal LEAVE_B1 { get; set; }
        public decimal LEAVE_B2 { get; set; }
        public decimal LEAVE_B3 { get; set; }
        public decimal LEAVE_B4 { get; set; }
        public decimal LEAVE_B5 { get; set; }
        public decimal LEAVE_B6 { get; set; }
        public decimal LEAVE_B7 { get; set; }
        public decimal LEAVE_B8 { get; set; }
        public decimal LEAVE_B9 { get; set; }

        // WT_A1 - E9 (money)
        public decimal WT_A1 { get; set; }
        public decimal WT_A2 { get; set; }
        public decimal WT_A3 { get; set; }
        public decimal WT_A4 { get; set; }
        public decimal WT_A5 { get; set; }
        public decimal WT_A6 { get; set; }
        public decimal WT_A7 { get; set; }
        public decimal WT_A8 { get; set; }
        public decimal WT_A9 { get; set; }
        public decimal WT_B1 { get; set; }
        public decimal WT_B2 { get; set; }
        public decimal WT_B3 { get; set; }
        public decimal WT_B4 { get; set; }
        public decimal WT_B5 { get; set; }
        public decimal WT_B6 { get; set; }
        public decimal WT_B7 { get; set; }
        public decimal WT_B8 { get; set; }
        public decimal WT_B9 { get; set; }
        public decimal WT_C1 { get; set; }
        public decimal WT_C2 { get; set; }
        public decimal WT_C3 { get; set; }
        public decimal WT_C4 { get; set; }
        public decimal WT_C5 { get; set; }
        public decimal WT_C6 { get; set; }
        public decimal WT_C7 { get; set; }
        public decimal WT_C8 { get; set; }
        public decimal WT_C9 { get; set; }
        public decimal WT_D1 { get; set; }
        public decimal WT_D2 { get; set; }
        public decimal WT_D3 { get; set; }
        public decimal WT_D4 { get; set; }
        public decimal WT_D5 { get; set; }
        public decimal WT_D6 { get; set; }
        public decimal WT_D7 { get; set; }
        public decimal WT_D8 { get; set; }
        public decimal WT_D9 { get; set; }
        public decimal WT_E1 { get; set; }
        public decimal WT_E2 { get; set; }
        public decimal WT_E3 { get; set; }
        public decimal WT_E4 { get; set; }
        public decimal WT_E5 { get; set; }
        public decimal WT_E6 { get; set; }
        public decimal WT_E7 { get; set; }
        public decimal WT_E8 { get; set; }
        public decimal WT_E9 { get; set; }

        // STR_EXTR_A1 - A9 (nvarchar(100))
        public string STR_EXTR_A1 { get; set; } = string.Empty;
        public string STR_EXTR_A2 { get; set; } = string.Empty;
        public string STR_EXTR_A3 { get; set; } = string.Empty;
        public string STR_EXTR_A4 { get; set; } = string.Empty;
        public string STR_EXTR_A5 { get; set; } = string.Empty;
        public string STR_EXTR_A6 { get; set; } = string.Empty;
        public string STR_EXTR_A7 { get; set; } = string.Empty;
        public string STR_EXTR_A8 { get; set; } = string.Empty;
        public string STR_EXTR_A9 { get; set; } = string.Empty;

        // EX_A1 - EX_M9 (money)
        public decimal EX_A1 { get; set; }
        public decimal EX_A2 { get; set; }
        public decimal EX_A3 { get; set; }
        public decimal EX_A4 { get; set; }
        public decimal EX_A5 { get; set; }
        public decimal EX_A6 { get; set; }
        public decimal EX_A7 { get; set; }
        public decimal EX_A8 { get; set; }
        public decimal EX_A9 { get; set; }
        public decimal EX_B1 { get; set; }
        public decimal EX_B2 { get; set; }
        public decimal EX_B3 { get; set; }
        public decimal EX_B4 { get; set; }
        public decimal EX_B5 { get; set; }
        public decimal EX_B6 { get; set; }
        public decimal EX_B7 { get; set; }
        public decimal EX_B8 { get; set; }
        public decimal EX_B9 { get; set; }
        public decimal EX_C1 { get; set; }
        public decimal EX_C2 { get; set; }
        public decimal EX_C3 { get; set; }
        public decimal EX_C4 { get; set; }
        public decimal EX_C5 { get; set; }
        public decimal EX_C6 { get; set; }
        public decimal EX_C7 { get; set; }
        public decimal EX_C8 { get; set; }
        public decimal EX_C9 { get; set; }
        public decimal EX_D1 { get; set; }
        public decimal EX_D2 { get; set; }
        public decimal EX_D3 { get; set; }
        public decimal EX_D4 { get; set; }
        public decimal EX_D5 { get; set; }
        public decimal EX_D6 { get; set; }
        public decimal EX_D7 { get; set; }
        public decimal EX_D8 { get; set; }
        public decimal EX_D9 { get; set; }
        public decimal EX_E1 { get; set; }
        public decimal EX_E2 { get; set; }
        public decimal EX_E3 { get; set; }
        public decimal EX_E4 { get; set; }
        public decimal EX_E5 { get; set; }
        public decimal EX_E6 { get; set; }
        public decimal EX_E7 { get; set; }
        public decimal EX_E8 { get; set; }
        public decimal EX_E9 { get; set; }
        public decimal EX_F1 { get; set; }
        public decimal EX_F2 { get; set; }
        public decimal EX_F3 { get; set; }
        public decimal EX_F4 { get; set; }
        public decimal EX_F5 { get; set; }
        public decimal EX_F6 { get; set; }
        public decimal EX_F7 { get; set; }
        public decimal EX_F8 { get; set; }
        public decimal EX_F9 { get; set; }

        public decimal NCC { get; set; }
        public int NPT { get; set; }
        public decimal GTBT { get; set; }
        public decimal DAYS_NOT_GO_WORK { get; set; }
        public decimal DAYS_OFF_WORK { get; set; }
        public int NUMBER_SENT { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public string USER_ID_MODIFIED { get; set; } = string.Empty;
        public DateTime DATE_CREATE { get; set; }
        public DateTime DATE_MODIFIED { get; set; }
        public string LOCAL_NETWORK { get; set; } = string.Empty;
        public string LOCAL_NETWORK_MODIFIED { get; set; } = string.Empty;
        public short ACTIVE { get; set; }

        // EX_G1 - EX_M9 (money)
        public decimal EX_G1 { get; set; }
        public decimal EX_G2 { get; set; }
        public decimal EX_G3 { get; set; }
        public decimal EX_G4 { get; set; }
        public decimal EX_G5 { get; set; }
        public decimal EX_G6 { get; set; }
        public decimal EX_G7 { get; set; }
        public decimal EX_G8 { get; set; }
        public decimal EX_G9 { get; set; }
        public decimal EX_H1 { get; set; }
        public decimal EX_H2 { get; set; }
        public decimal EX_H3 { get; set; }
        public decimal EX_H4 { get; set; }
        public decimal EX_H5 { get; set; }
        public decimal EX_H6 { get; set; }
        public decimal EX_H7 { get; set; }
        public decimal EX_H8 { get; set; }
        public decimal EX_H9 { get; set; }
        public decimal EX_I1 { get; set; }
        public decimal EX_I2 { get; set; }
        public decimal EX_I3 { get; set; }
        public decimal EX_I4 { get; set; }
        public decimal EX_I5 { get; set; }
        public decimal EX_I6 { get; set; }
        public decimal EX_I7 { get; set; }
        public decimal EX_I8 { get; set; }
        public decimal EX_I9 { get; set; }
        public decimal EX_K1 { get; set; }
        public decimal EX_K2 { get; set; }
        public decimal EX_K3 { get; set; }
        public decimal EX_K4 { get; set; }
        public decimal EX_K5 { get; set; }
        public decimal EX_K6 { get; set; }
        public decimal EX_K7 { get; set; }
        public decimal EX_K8 { get; set; }
        public decimal EX_K9 { get; set; }
        public decimal EX_L1 { get; set; }
        public decimal EX_L2 { get; set; }
        public decimal EX_L3 { get; set; }
        public decimal EX_L4 { get; set; }
        public decimal EX_L5 { get; set; }
        public decimal EX_L6 { get; set; }
        public decimal EX_L7 { get; set; }
        public decimal EX_L8 { get; set; }
        public decimal EX_L9 { get; set; }
        public decimal EX_M1 { get; set; }
        public decimal EX_M2 { get; set; }
        public decimal EX_M3 { get; set; }
        public decimal EX_M4 { get; set; }
        public decimal EX_M5 { get; set; }
        public decimal EX_M6 { get; set; }
        public decimal EX_M7 { get; set; }
        public decimal EX_M8 { get; set; }
        public decimal EX_M9 { get; set; }
    }
}
