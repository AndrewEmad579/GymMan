namespace DotnetAPI.Dtos
{
    public partial class MemberForRegistrationDto
    {
        public string Email {get; set;}
        public string Password {get; set;}
        public string PasswordConfirm {get; set;}
        public string FirstName {get; set;}
        public string LastName {get; set;}
        public string PhoneNumber {get; set;}
        public DateTime DateOfBirth {get; set;}
        public string Gender {get; set;}
        public string Address {get; set;}
        public int MembershipId {get; set;}
        public int? TrainerId {get; set;}

        public MemberForRegistrationDto()
        {
            if (Email == null)
            {
                Email = "";
            }
            if (Password == null)
            {
                Password = "";
            }
            if (PasswordConfirm == null)
            {
                PasswordConfirm = "";
            }
            if (FirstName == null)
            {
                FirstName = "";
            }
            if (LastName == null)
            {
                LastName = "";
            }
            if (PhoneNumber == null)
            {
                PhoneNumber = "";
            }
            if (Gender == null)
            {
                Gender = "";
            }
            if (Address == null)
            {
                Address = "";
            }
        }
    }
}

