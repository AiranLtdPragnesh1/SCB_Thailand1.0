using System.ComponentModel.DataAnnotations;

namespace ICS_Thailand.Models
{
    public class Batch
    {
        [Key]
        public long BatchID { get; set; }
        public long? BatchNo { get; set; }
        public int? LocationID { get; set; }
        public string? LocationName { get; set; }
        public DateTime? BatchDate { get; set; }
        public int? BatchStatus { get; set; }
        public int? Report_Status { get; set; }
        public decimal? BatchAmount { get; set; }
        public int? TotalSlips { get; set; }
        public int? TotalChqs { get; set; }
        public string? XMLFileName { get; set; }
        public string? GEFUFileName { get; set; }
        public string? ImgFileName { get; set; }
        public string? ClearingType { get; set; }
        public int? Scan_By { get; set; }
        public int? RR_By { get; set; }
        public int? M_By { get; set; }
        public int? C_By { get; set; }
        public int? Q_By { get; set; }
        public int? CHI_By { get; set; }
        public int? GEFU_By { get; set; }
        public int? User_Lock { get; set; }
        public int? Batch_Type { get; set; }
        public int? IsDeleted { get; set; }
        public int? Deleted_By { get; set; }
        public DateTime? Deleted_Date { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
