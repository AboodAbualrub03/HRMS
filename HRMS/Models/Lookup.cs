namespace HRMS.Models
{
    public class Lookup
    {
        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int MajorCode { get; set; }
        public int MinorCode { get; set; }
       
    }
}
