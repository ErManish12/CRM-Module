using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;


namespace CRM.Models
{
    public class ProviderDetails
    {
        public string ProviderName { get; set; }
        public string ProviderType { get; set; }
        public string ProviderNPI { get; set; }
        public string ProviderContact { get; set; }
        public string ProviderEmail { get; set; }
        public string ApplicationSubmitDate { get; set; }
        public string RequestType { get; set; }
        public string ApplicationStatus { get; set; }
        public string AllocationDate { get; set; }
        public string StateApplication { get; set; }
        public string SubmittedDocument { get; set; }
        public string AlreadyCredIn24Month { get; set; }
        public string NPDBCheck { get; set; }
        public string FederalStateOIG { get; set; }
        public string SAM { get; set; }
        public string StateLicenseVerification { get; set; }
        public string DEARegistration { get; set; }
        public string BoardCertificationVerification { get; set; }
        public string EducationVerification { get; set; }
        public string MedicareOptOutQuery { get; set; }
        public string InitialRequestDate { get; set; }
        public string FollowUp1 { get; set; }
        public string FollowUp2 { get; set; }
        public string FollowUp3 { get; set; }
        public string CommitteeSubmitDate { get; set; }
        public string CommitteeDecisionDate { get; set; }
        public string Comments { get; set; }
        public string User { get; set; }
        public string Auditor { get; set; }
        public string Status { get; set; }
        public string AssignedBy { get; set; }
        public string AssignedDate { get; set; }
        public string CompletedDate { get; set; }
            
    }
}
