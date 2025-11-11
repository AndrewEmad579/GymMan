using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Dapper;
using DotnetAPI.Data;
using DotnetAPI.Dtos;
using DotnetAPI.Helpers;
using DotnetAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace DotnetAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class MemberAuthController : ControllerBase
    {
        private readonly DataContextDapper _dapper;
        private readonly AuthHelper _authHelper;
        private readonly ReusableSql _reusableSql;
        private readonly IMapper _mapper;

        public MemberAuthController(IConfiguration config)
        {
            _dapper = new DataContextDapper(config, "GymConnection");
            _authHelper = new AuthHelper(config, "GymConnection");
            _reusableSql = new ReusableSql(config, "GymConnection");
            _mapper = new Mapper(new MapperConfiguration(cfg => 
            {
                cfg.CreateMap<MemberForRegistrationDto, Member>();
            }));
        }

        [AllowAnonymous]
        [HttpPost("Register")]
        public IActionResult Register(MemberForRegistrationDto memberForRegistration)
        {
            if (memberForRegistration.Password == memberForRegistration.PasswordConfirm)
            {
                string sqlCheckMemberExists = "SELECT Email FROM GymAppSchema.Auth WHERE Email = '" +
                    memberForRegistration.Email + "'";

                IEnumerable<string> existingMembers = _dapper.LoadData<string>(sqlCheckMemberExists);
                if (existingMembers.Count() == 0)
                {
                    UserForLoginDto memberForSetPassword = new UserForLoginDto() {
                        Email = memberForRegistration.Email,
                        Password = memberForRegistration.Password
                    };
                    if (_authHelper.SetPassword(memberForSetPassword, "GymAppSchema"))
                    {
                        Member member = _mapper.Map<Member>(memberForRegistration);
                        member.Active = true;
                        member.JoinDate = DateTime.Now;

                        if (_reusableSql.UpsertMember(member))
                        {
                            return Ok();
                        }
                        throw new Exception("Failed to add member.");
                    }
                    throw new Exception("Failed to register member.");
                }
                throw new Exception("Member with this email already exists!");
            }
            throw new Exception("Passwords do not match!");
        }

        [HttpPut("ResetPassword")]
        public IActionResult ResetPassword(MemberForLoginDto memberForSetPassword)
        {
            UserForLoginDto userForSetPassword = new UserForLoginDto() {
                Email = memberForSetPassword.Email,
                Password = memberForSetPassword.Password
            };
            if (_authHelper.SetPassword(userForSetPassword, "GymAppSchema"))
            {
                return Ok();
            }
            throw new Exception("Failed to update password!");
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public IActionResult Login(MemberForLoginDto memberForLogin)
        {
            string sqlForHashAndSalt = @"EXEC GymAppSchema.spLoginConfirmation_Get 
                @Email = @EmailParam";

            DynamicParameters sqlParameters = new DynamicParameters();

            sqlParameters.Add("@EmailParam", memberForLogin.Email, DbType.String);

            MemberForLoginConfirmationDto memberForConfirmation = _dapper
                .LoadDataSingleWithParameters<MemberForLoginConfirmationDto>(sqlForHashAndSalt, sqlParameters);

            byte[] passwordHash = _authHelper.GetPasswordHash(memberForLogin.Password, memberForConfirmation.PasswordSalt);

            for (int index = 0; index < passwordHash.Length; index++)
            {
                if (passwordHash[index] != memberForConfirmation.PasswordHash[index]){
                    return StatusCode(401, "Incorrect password!");
                }
            }

            string memberIdSql = @"
                SELECT MemberId FROM GymAppSchema.Members WHERE Email = '" +
                memberForLogin.Email + "'";

            int memberId = _dapper.LoadDataSingle<int>(memberIdSql);

            return Ok(new Dictionary<string, string> {
                {"token", _authHelper.CreateToken(memberId)}
            });
        }

        [HttpGet("RefreshToken")]
        public string RefreshToken()
        {
            string memberIdSql = @"
                SELECT MemberId FROM GymAppSchema.Members WHERE MemberId = " +
                User.FindFirst("userId")?.Value;
            
            int memberId = _dapper.LoadDataSingle<int>(memberIdSql);

            return _authHelper.CreateToken(memberId);
        }

    }
}

