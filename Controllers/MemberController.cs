using System.Data;
using Dapper;
using DotnetAPI.Data;
using DotnetAPI.Dtos;
using DotnetAPI.Helpers;
using DotnetAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAPI.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class MemberController : ControllerBase
{
    private readonly DataContextDapper _dapper;
    private readonly ReusableSql _reusableSql;
    public MemberController(IConfiguration config)
    {
        _dapper = new DataContextDapper(config, "GymConnection");
        _reusableSql = new ReusableSql(config, "GymConnection");
    }
    
    [HttpGet("TestConnection")]
    public DateTime TestConnection()
    {
        return _dapper.LoadDataSingle<DateTime>("SELECT GETDATE()");
    }

    [HttpGet("GetMembers/{memberId}/{isActive}")]
    public IEnumerable<Member> GetMembers(int memberId, bool isActive)
    {
        string sql = @"EXEC GymAppSchema.spMembers_Get";
        string stringParameters = "";
        DynamicParameters sqlParameters = new DynamicParameters();
        
        if (memberId != 0)
        {
            stringParameters += ", @MemberId=@MemberIdParameter";
            sqlParameters.Add("@MemberIdParameter", memberId, DbType.Int32 );
        } 
        if (isActive)
        {
            stringParameters += ", @Active=@ActiveParameter";
            sqlParameters.Add("@ActiveParameter", isActive, DbType.Boolean );
        }

        if (stringParameters.Length > 0)
        {
            sql += stringParameters.Substring(1);
        }

        IEnumerable<Member> members = _dapper.LoadDataWithParameters<Member>(sql, sqlParameters);
        return members;
    }
    
    [HttpPut("UpsertMember")]
    public IActionResult UpsertMember(Member member)
    {
        if (_reusableSql.UpsertMember(member))
        {
            return Ok();
        } 

        throw new Exception("Failed to Update Member");
    }

    [HttpDelete("DeleteMember/{memberId}")]
    public IActionResult DeleteMember(int memberId)
    {
        string sql = @"GymAppSchema.spMember_Delete
            @MemberId = @MemberIdParameter";

        DynamicParameters sqlParameters = new DynamicParameters();
        sqlParameters.Add("@MemberIdParameter", memberId, DbType.Int32);

        if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
        {
            return Ok();
        } 

        throw new Exception("Failed to Delete Member");
    }
}

