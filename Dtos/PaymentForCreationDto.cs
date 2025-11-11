namespace DotnetAPI.Dtos
{
    public partial class PaymentForCreationDto
    {
        public int MembershipId {get; set;}
        public decimal Amount {get; set;}
        public string PaymentType {get; set;}
        public string PaymentMethod {get; set;}
        public DateTime PaymentDate {get; set;}
        public DateTime DueDate {get; set;}
        public string TransactionId {get; set;}
        public string Notes {get; set;}

        public PaymentForCreationDto()
        {
            if (PaymentType == null)
            {
                PaymentType = "";
            }
            if (PaymentMethod == null)
            {
                PaymentMethod = "";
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

