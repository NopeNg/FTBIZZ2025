using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Incosaf
{
    [Table("INFCMS_CONTRACT_VIEW")]
    public class Infcms_Contract_View
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("MaHD")]
        public string? MaHD { get; set; }
        [Column("MaHD_Old")]
        public string? MaHD_Old { get; set; }
        [Column("Name")]
        public string? Name { get; set; }
        [Column("CreateDate")]
        public DateTime CreateDate { get; set; }
        [Column("SignDate")]
        public DateTime? SignDate { get; set; }
        [Column("NgayThucHien")]
        public DateTime? NgayThucHien { get; set; }
        [Column("ResponsibilityA")]
        public string? ResponsibilityA { get; set; }
        [Column("ResponsibilityB")]
        public string? ResponsibilityB { get; set; }
        [Column("PaymentMethod")]
        public string? PaymentMethod { get; set; }
        [Column("Commitments")]
        public string? Commitments { get; set; }
        [Column("Effective")]
        public string? Effective { get; set; }
        [Column("Status")]
        public int Status { get; set; }
        [Column("Value")]
        public double Value { get; set; }
        [Column("TienTruThue")]
        public double TienTruThue { get; set; }
        [Column("TongTienVe")]
        public double TongTienVe { get; set; }
        [Column("TongTienXuatHoaDon")]
        public double TongTienXuatHoaDon { get; set; }
        [Column("RatioOfCompany")]
        public double RatioOfCompany { get; set; }
        [Column("RatioOfInternal")]
        public double RatioOfInternal { get; set; }
        [Column("vatType")]
        public int VatType { get; set; }
        [Column("VAT")]
        public double VAT { get; set; }
        [Column("Finished")]
        public bool Finished { get; set; }
        [Column("IsGiayDeNghi")]
        public bool IsGiayDeNghi { get; set; }
        [Column("customer_Id")]
        public int Customer_Id { get; set; }
        [Column("own_Id")]
        public int? Own_Id { get; set; }
        [Column("Proprietor_Id")]
        public int? Proprietor_Id { get; set; }
        [Column("NguoiLienHe")]
        public string? NguoiLienHe { get; set; }
        [Column("DienThoaiNguoiLienHe")]
        public string? DienThoaiNguoiLienHe { get; set; }
        [Column("DiaDiemThucHien")]
        public string? DiaDiemThucHien { get; set; }
        [Column("RatioOfGroup")]
        public double RatioOfGroup { get; set; }
        [Column("KDV1_Id")]
        public int? KDV1_Id { get; set; }
        [Column("KDV2_Id")]
        public int? KDV2_Id { get; set; }
    }
}
