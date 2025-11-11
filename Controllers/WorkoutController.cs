using System.Data;
using Dapper;
using DotnetAPI.Data;
using DotnetAPI.Dtos;
using DotnetAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class WorkoutController : ControllerBase
    {
        private readonly DataContextDapper _dapper;
        public WorkoutController(IConfiguration config)
        {
            _dapper = new DataContextDapper(config, "GymConnection");
        }

        [HttpGet("Workouts/{workoutId}/{memberId}/{searchParam}")]
        public IEnumerable<Workout> GetWorkouts(int workoutId = 0, int memberId = 0, string searchParam = "None")
        {
            string sql = @"EXEC GymAppSchema.spWorkouts_Get";
            string stringParameters = "";

            DynamicParameters sqlParameters = new DynamicParameters();
            if (workoutId != 0)
            {
                stringParameters += ", @WorkoutId=@WorkoutIdParameter";
                sqlParameters.Add("@WorkoutIdParameter", workoutId, DbType.Int32);
            }
            if (memberId != 0)
            {
                stringParameters += ", @MemberId=@MemberIdParameter";
                sqlParameters.Add("@MemberIdParameter", memberId, DbType.Int32);
            }
            if (searchParam.ToLower() != "none")
            {
                stringParameters += ", @SearchValue=@SearchValueParameter";
                sqlParameters.Add("@SearchValueParameter", searchParam, DbType.String);
            }

            if (stringParameters.Length > 0)
            {
                sql += stringParameters.Substring(1);
            }

            return _dapper.LoadDataWithParameters<Workout>(sql, sqlParameters);
        }

        [HttpGet("MyWorkouts")]
        public IEnumerable<Workout> GetMyWorkouts()
        {
            string sql = @"EXEC GymAppSchema.spWorkouts_Get @MemberId=@MemberIdParameter";
            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@MemberIdParameter", this.User.FindFirst("userId")?.Value, DbType.Int32);

            return _dapper.LoadDataWithParameters<Workout>(sql, sqlParameters);
        }

        [HttpPut("UpsertWorkout")]
        public IActionResult UpsertWorkout(Workout workoutToUpsert)
        {
            string sql = @"EXEC GymAppSchema.spWorkouts_Upsert
                @MemberId=@MemberIdParameter, 
                @WorkoutType=@WorkoutTypeParameter, 
                @WorkoutName=@WorkoutNameParameter,
                @Description=@DescriptionParameter,
                @WorkoutDate=@WorkoutDateParameter,
                @DurationMinutes=@DurationMinutesParameter,
                @CaloriesBurned=@CaloriesBurnedParameter,
                @Notes=@NotesParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@MemberIdParameter", this.User.FindFirst("userId")?.Value, DbType.Int32);
            sqlParameters.Add("@WorkoutTypeParameter", workoutToUpsert.WorkoutType, DbType.String);
            sqlParameters.Add("@WorkoutNameParameter", workoutToUpsert.WorkoutName, DbType.String);
            sqlParameters.Add("@DescriptionParameter", workoutToUpsert.Description, DbType.String);
            sqlParameters.Add("@WorkoutDateParameter", workoutToUpsert.WorkoutDate, DbType.DateTime);
            sqlParameters.Add("@DurationMinutesParameter", workoutToUpsert.DurationMinutes, DbType.Int32);
            sqlParameters.Add("@CaloriesBurnedParameter", workoutToUpsert.CaloriesBurned, DbType.Decimal);
            sqlParameters.Add("@NotesParameter", workoutToUpsert.Notes, DbType.String);

            if (workoutToUpsert.WorkoutId > 0)
            {
                sql += ", @WorkoutId=@WorkoutIdParameter";
                sqlParameters.Add("@WorkoutIdParameter", workoutToUpsert.WorkoutId, DbType.Int32);
            }

            if (workoutToUpsert.TrainerId.HasValue)
            {
                sql += ", @TrainerId=@TrainerIdParameter";
                sqlParameters.Add("@TrainerIdParameter", workoutToUpsert.TrainerId, DbType.Int32);
            }

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to upsert workout!");
        }


        [HttpDelete("Workout/{workoutId}")]
        public IActionResult DeleteWorkout(int workoutId)
        {
            string sql = @"EXEC GymAppSchema.spWorkout_Delete 
                @MemberId=@MemberIdParameter, 
                @WorkoutId=@WorkoutIdParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@MemberIdParameter", this.User.FindFirst("userId")?.Value, DbType.Int32);
            sqlParameters.Add("@WorkoutIdParameter", workoutId, DbType.Int32);

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to delete workout!");
        }
    }
}

