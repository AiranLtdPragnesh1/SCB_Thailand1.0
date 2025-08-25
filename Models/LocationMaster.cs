using System.ComponentModel.DataAnnotations;

namespace ICS_Thailand.Models
{
    public class LocationMaster
    {
        [Key]
        public int LocationID { get; set; }
        public string LocationName { get; set; }
        public string LocCode { get; set; }
        public string? CHMCode { get; set; }
        public string? VendorName { get; set; }
        public string? HubLocationName { get; set; }
        public string? HubLocationId { get; set; }
        public string? TruncatingRoutNo { get; set; }
        public string? IFSCCode { get; set; }
        public string? ClearingTypeGefu { get; set; }
        public string? ClearingTypeXML { get; set; }
        public string? TransactionBranch { get; set; }
        public string? TransMne { get; set; }
        public string? firstThree0Digit { get; set; }
        public string? lastThree0Digit { get; set; }
        public long? StartBatchNo { get; set; }
        public long? EndBatchNo { get; set; }
        public string? DNUFileName { get; set; }
        public string? Trf_Micr { get; set; }
        public string? Prefix { get; set; }
        public string? File_Host { get; set; }
        public string? File_Port { get; set; }
        public string? File_Username { get; set; }
        public string? File_Password { get; set; }
        public string? File_SshHostKeyFingerprint { get; set; }
        public string? File_PrivateKeyPath { get; set; }
        public string? File_Passphrase { get; set; }
        public string? File_RemoteDirectory { get; set; }
        public string? File_RemoteDirectory_G { get; set; }

        //public ICollection<UserMaster> Users { get; set; }
    }
}
