namespace DotnetAPI.Models
{
    public partial class Trainer
    {
        public int TrainerId {get; set;}
        public string FirstName {get; set;}
        public string LastName {get; set;}
        public string Email {get; set;}
        public string PhoneNumber {get; set;}
        public string Specialization {get; set;}
        public string Certification {get; set;}
        public decimal HourlyRate {get; set;}
        public bool Active {get; set;}
        public DateTime HireDate {get; set;}

        public Trainer()
        {
            if (FirstName == null)
            {
                FirstName = "";
            }
            if (LastName == null)
            {
                LastName = "";
            }
            if (Email == null)
            {
                Email = "";
            }
            if (PhoneNumber == null)
            {
                PhoneNumber = "";
            }
            if (Specialization == null)
            {
                Specialization = "";
            }
            if (Certification == null)
            {
                Certification = "";
            }
        }
    }
}

