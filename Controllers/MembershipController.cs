using System.Data;
using Dapper;
using DotnetAPI.Data;
using DotnetAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class MembershipController : ControllerBase
    {
        private readonly DataContextDapper _dapper;
        public MembershipController(IConfiguration config)
        {
            _dapper = new DataContextDapper(config, "GymConnection");
        }

        [HttpGet("Memberships/{membershipId}/{isActive}")]
        public IEnumerable<Membership> GetMemberships(int membershipId = 0, bool isActive = true)
        {
            string sql = @"EXEC GymAppSchema.spMemberships_Get";
            string stringParameters = "";

            DynamicParameters sqlParameters = new DynamicParameters();
            if (membershipId != 0)
            {
                stringParameters += ", @MembershipId=@MembershipIdParameter";
                sqlParameters.Add("@MembershipIdParameter", membershipId, DbType.Int32);
            }
            if (isActive)
            {
                stringParameters += ", @Active=@ActiveParameter";
                sqlParameters.Add("@ActiveParameter", isActive, DbType.Boolean);
            }

            if (stringParameters.Length > 0)
            {
                sql += stringParameters.Substring(1);
            }

            return _dapper.LoadDataWithParameters<Membership>(sql, sqlParameters);
        }

        [HttpPut("UpsertMembership")]
        public IActionResult UpsertMembership(Membership membership)
        {
            string sql = @"EXEC GymAppSchema.spMemberships_Upsert
                @MembershipType=@MembershipTypeParameter, 
                @Description=@DescriptionParameter,
                @MonthlyFee=@MonthlyFeeParameter,
                @DurationMonths=@DurationMonthsParameter,
                @Active=@ActiveParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@MembershipTypeParameter", membership.MembershipType, DbType.String);
            sqlParameters.Add("@DescriptionParameter", membership.Description, DbType.String);
            sqlParameters.Add("@MonthlyFeeParameter", membership.MonthlyFee, DbType.Decimal);
            sqlParameters.Add("@DurationMonthsParameter", membership.DurationMonths, DbType.Int32);
            sqlParameters.Add("@ActiveParameter", membership.Active, DbType.Boolean);

            if (membership.MembershipId > 0)
            {
                sql += ", @MembershipId=@MembershipIdParameter";
                sqlParameters.Add("@MembershipIdParameter", membership.MembershipId, DbType.Int32);
            }

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to upsert membership!");
        }

        [HttpDelete("Membership/{membershipId}")]
        public IActionResult DeleteMembership(int membershipId)
        {
            string sql = @"EXEC GymAppSchema.spMembership_Delete 
                @MembershipId=@MembershipIdParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@MembershipIdParameter", membershipId, DbType.Int32);

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to delete membership!");
        }
    }
}

