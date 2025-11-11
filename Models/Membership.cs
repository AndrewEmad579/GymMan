namespace DotnetAPI.Models
{
    public partial class Membership
    {
        public int MembershipId {get; set;}
        public string MembershipType {get; set;}
        public string Description {get; set;}
        public decimal MonthlyFee {get; set;}
        public int DurationMonths {get; set;}
        public bool Active {get; set;}
        public DateTime CreatedDate {get; set;}

        public Membership()
        {
            if (MembershipType == null)
            {
                MembershipType = "";
            }
            if (Description == null)
            {
                Description = "";
            }
        }
    }
}

