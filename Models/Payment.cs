namespace DotnetAPI.Models
{
    public partial class Payment
    {
        public int PaymentId {get; set;}
        public int MemberId {get; set;}
        public int MembershipId {get; set;}
        public decimal Amount {get; set;}
        public string PaymentType {get; set;}
        public string PaymentMethod {get; set;}
        public DateTime PaymentDate {get; set;}
        public DateTime DueDate {get; set;}
        public string Status {get; set;}
        public string TransactionId {get; set;}
        public string Notes {get; set;}
        public DateTime CreatedDate {get; set;}

        public Payment()
        {
            if (PaymentType == null)
            {
                PaymentType = "";
            }
            if (PaymentMethod == null)
            {
                PaymentMethod = "";
            }
            if (Status == null)
            {
                Status = "";
            }
            if (TransactionId == null)
            {
                TransactionId = "";
            }
            if (Notes == null)
            {
                Notes = "";
            }
        }
    }
}

