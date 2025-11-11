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
    public class TrainerController : ControllerBase
    {
        private readonly DataContextDapper _dapper;
        public TrainerController(IConfiguration config)
        {
            _dapper = new DataContextDapper(config, "GymConnection");
        }

        [HttpGet("Trainers/{trainerId}/{isActive}")]
        public IEnumerable<Trainer> GetTrainers(int trainerId = 0, bool isActive = true)
        {
            string sql = @"EXEC GymAppSchema.spTrainers_Get";
            string stringParameters = "";

            DynamicParameters sqlParameters = new DynamicParameters();
            if (trainerId != 0)
            {
                stringParameters += ", @TrainerId=@TrainerIdParameter";
                sqlParameters.Add("@TrainerIdParameter", trainerId, DbType.Int32);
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

            return _dapper.LoadDataWithParameters<Trainer>(sql, sqlParameters);
        }

        [HttpPut("UpsertTrainer")]
        public IActionResult UpsertTrainer(Trainer trainer)
        {
            string sql = @"EXEC GymAppSchema.spTrainers_Upsert
                @FirstName=@FirstNameParameter, 
                @LastName=@LastNameParameter,
                @Email=@EmailParameter,
                @PhoneNumber=@PhoneNumberParameter,
                @Specialization=@SpecializationParameter,
                @Certification=@CertificationParameter,
                @HourlyRate=@HourlyRateParameter,
                @Active=@ActiveParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@FirstNameParameter", trainer.FirstName, DbType.String);
            sqlParameters.Add("@LastNameParameter", trainer.LastName, DbType.String);
            sqlParameters.Add("@EmailParameter", trainer.Email, DbType.String);
            sqlParameters.Add("@PhoneNumberParameter", trainer.PhoneNumber, DbType.String);
            sqlParameters.Add("@SpecializationParameter", trainer.Specialization, DbType.String);
            sqlParameters.Add("@CertificationParameter", trainer.Certification, DbType.String);
            sqlParameters.Add("@HourlyRateParameter", trainer.HourlyRate, DbType.Decimal);
            sqlParameters.Add("@ActiveParameter", trainer.Active, DbType.Boolean);

            if (trainer.TrainerId > 0)
            {
                sql += ", @TrainerId=@TrainerIdParameter";
                sqlParameters.Add("@TrainerIdParameter", trainer.TrainerId, DbType.Int32);
            }

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to upsert trainer!");
        }

        [HttpDelete("Trainer/{trainerId}")]
        public IActionResult DeleteTrainer(int trainerId)
        {
            string sql = @"EXEC GymAppSchema.spTrainer_Delete 
                @TrainerId=@TrainerIdParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@TrainerIdParameter", trainerId, DbType.Int32);

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to delete trainer!");
        }
    }
}

