namespace docuServiceCards.Models
{
    public class DocuData
    {
        public string Year { get; set; }
        public string CriminalCaseNumber { get; set; }
        public string MessageRegistrationNumber { get; set; }
        public DateTime MessageRegistrationDate { get; set; }
        public DateTime? DateCrime { get; set; }
        public DateTime? DateInit { get; set; }
        public string? Article { get; set; }
        public string? Part { get; set; }
        public string? Point { get; set; }
        public string? Category { get; set; }
        public string? Direction { get; set; }
        public decimal? DamageTotal { get; set; }
        public string? CrimeLocation { get; set; }
        public string? CrimeLocationOkato { get; set; }
        public string? AdditionalCharacteristics { get; set; }
        public string? DetectionService { get; set; }
        public string? VictimSocialStatus { get; set; }
        public string? VictimOfficialPosition { get; set; }
        public string? CriminalSocialStatus { get; set; }
        public string? CriminalOfficialPosition { get; set; }
        public string? CrimeMethod { get; set; }
        public string? CrimeMotive { get; set; }
    }
}