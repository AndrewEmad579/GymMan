using System.Data;
using Dapper;
using DotnetAPI.Data;
using DotnetAPI.Models;

namespace DotnetAPI.Helpers
{
    public class ReusableSql
    {
        private readonly DataContextDapper _dapper;
        public ReusableSql(IConfiguration config, string connectionStringName = "DefaultConnection")
        {
            _dapper = new DataContextDapper(config, connectionStringName);
        }

        public bool UpsertUser(UserComplete user)
        {
            string sql = @"EXEC TutorialAppSchema.spUser_Upsert
                @FirstName = @FirstNameParameter, 
                @LastName = @LastNameParameter, 
                @Email = @EmailParameter, 
                @Gender = @GenderParameter, 
                @Active = @ActiveParameter, 
                @JobTitle = @JobTitleParameter, 
                @Department = @DepartmentParameter, 
                @Salary = @SalaryParameter, 
                @UserId = @UserIdParameter";

            DynamicParameters sqlParameters = new DynamicParameters();

            sqlParameters.Add("@FirstNameParameter", user.FirstName, DbType.String);
            sqlParameters.Add("@LastNameParameter", user.LastName, DbType.String);
            sqlParameters.Add("@EmailParameter", user.Email, DbType.String);
            sqlParameters.Add("@GenderParameter", user.Gender, DbType.String);
            sqlParameters.Add("@ActiveParameter", user.Active, DbType.Boolean);
            sqlParameters.Add("@JobTitleParameter", user.JobTitle, DbType.String);
            sqlParameters.Add("@DepartmentParameter", user.Department, DbType.String);
            sqlParameters.Add("@SalaryParameter", user.Salary, DbType.Decimal);
            sqlParameters.Add("@UserIdParameter", user.UserId, DbType.Int32);

            return _dapper.ExecuteSqlWithParameters(sql, sqlParameters);
        }

        public bool UpsertMember(Member member)
        {
            string sql = @"EXEC GymAppSchema.spMember_Upsert
                @FirstName = @FirstNameParameter, 
                @LastName = @LastNameParameter, 
                @Email = @EmailParameter, 
                @PhoneNumber = @PhoneNumberParameter, 
                @DateOfBirth = @DateOfBirthParameter, 
                @Gender = @GenderParameter, 
                @Address = @AddressParameter, 
                @Active = @ActiveParameter, 
                @JoinDate = @JoinDateParameter, 
                @MembershipId = @MembershipIdParameter, 
                @TrainerId = @TrainerIdParameter, 
                @MemberId = @MemberIdParameter";

            DynamicParameters sqlParameters = new DynamicParameters();

            sqlParameters.Add("@FirstNameParameter", member.FirstName, DbType.String);
            sqlParameters.Add("@LastNameParameter", member.LastName, DbType.String);
            sqlParameters.Add("@EmailParameter", member.Email, DbType.String);
            sqlParameters.Add("@PhoneNumberParameter", member.PhoneNumber, DbType.String);
            sqlParameters.Add("@DateOfBirthParameter", member.DateOfBirth, DbType.DateTime);
            sqlParameters.Add("@GenderParameter", member.Gender, DbType.String);
            sqlParameters.Add("@AddressParameter", member.Address, DbType.String);
            sqlParameters.Add("@ActiveParameter", member.Active, DbType.Boolean);
            sqlParameters.Add("@JoinDateParameter", member.JoinDate, DbType.DateTime);
            sqlParameters.Add("@MembershipIdParameter", member.MembershipId, DbType.Int32);
            sqlParameters.Add("@TrainerIdParameter", member.TrainerId, DbType.Int32);
            sqlParameters.Add("@MemberIdParameter", member.MemberId, DbType.Int32);

            return _dapper.ExecuteSqlWithParameters(sql, sqlParameters);
        }
    }
}