namespace CareerPage.Core.Entities
{
    public class Job
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobFunction { get; set; } = string.Empty;
        public DateTime PostingDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Responsibilities { get; set; } = string.Empty;
        public string Qualifications { get; set; } = string.Empty;
    }
}