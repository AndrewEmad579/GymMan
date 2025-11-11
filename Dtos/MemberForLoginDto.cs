namespace DotnetAPI.Dtos
{
    public partial class MemberForLoginDto
    {
        public string Email {get; set;}
        public string Password {get; set;}
        public MemberForLoginDto()
        {
            if (Email == null)
            {
                Email = "";
            }
            if (Password == null)
            {
                Password = "";
            }
        }
    }
}

