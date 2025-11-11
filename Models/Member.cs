namespace DotnetAPI.Models
{
    public partial class Member
    {
        public int MemberId {get; set;}
        public string FirstName {get; set;}
        public string LastName {get; set;}
        public string Email {get; set;}
        public string PhoneNumber {get; set;}
        public DateTime DateOfBirth {get; set;}
        public string Gender {get; set;}
        public string Address {get; set;}
        public bool Active {get; set;}
        public DateTime JoinDate {get; set;}
        public int MembershipId {get; set;}
        public int? TrainerId {get; set;}

        public Member()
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

