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
    public class PaymentController : ControllerBase
    {
        private readonly DataContextDapper _dapper;
        public PaymentController(IConfiguration config)
        {
            _dapper = new DataContextDapper(config, "GymConnection");
        }

        [HttpGet("Payments/{paymentId}/{memberId}/{status}")]
        public IEnumerable<Payment> GetPayments(int paymentId = 0, int memberId = 0, string status = "None")
        {
            string sql = @"EXEC GymAppSchema.spPayments_Get";
            string stringParameters = "";

            DynamicParameters sqlParameters = new DynamicParameters();
            if (paymentId != 0)
            {
                stringParameters += ", @PaymentId=@PaymentIdParameter";
                sqlParameters.Add("@PaymentIdParameter", paymentId, DbType.Int32);
            }
            if (memberId != 0)
            {
                stringParameters += ", @MemberId=@MemberIdParameter";
                sqlParameters.Add("@MemberIdParameter", memberId, DbType.Int32);
            }
            if (status.ToLower() != "none")
            {
                stringParameters += ", @Status=@StatusParameter";
                sqlParameters.Add("@StatusParameter", status, DbType.String);
            }

            if (stringParameters.Length > 0)
            {
                sql += stringParameters.Substring(1);
            }

            return _dapper.LoadDataWithParameters<Payment>(sql, sqlParameters);
        }

        [HttpGet("MyPayments")]
        public IEnumerable<Payment> GetMyPayments()
        {
            string sql = @"EXEC GymAppSchema.spPayments_Get @MemberId=@MemberIdParameter";
            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@MemberIdParameter", this.User.FindFirst("userId")?.Value, DbType.Int32);

            return _dapper.LoadDataWithParameters<Payment>(sql, sqlParameters);
        }

        [HttpPut("UpsertPayment")]
        public IActionResult UpsertPayment(Payment payment)
        {
            string sql = @"EXEC GymAppSchema.spPayments_Upsert
                @MemberId=@MemberIdParameter, 
                @MembershipId=@MembershipIdParameter,
                @Amount=@AmountParameter,
                @PaymentType=@PaymentTypeParameter,
                @PaymentMethod=@PaymentMethodParameter,
                @PaymentDate=@PaymentDateParameter,
                @DueDate=@DueDateParameter,
                @Status=@StatusParameter,
                @TransactionId=@TransactionIdParameter,
                @Notes=@NotesParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@MemberIdParameter", this.User.FindFirst("userId")?.Value, DbType.Int32);
            sqlParameters.Add("@MembershipIdParameter", payment.MembershipId, DbType.Int32);
            sqlParameters.Add("@AmountParameter", payment.Amount, DbType.Decimal);
            sqlParameters.Add("@PaymentTypeParameter", payment.PaymentType, DbType.String);
            sqlParameters.Add("@PaymentMethodParameter", payment.PaymentMethod, DbType.String);
            sqlParameters.Add("@PaymentDateParameter", payment.PaymentDate, DbType.DateTime);
            sqlParameters.Add("@DueDateParameter", payment.DueDate, DbType.DateTime);
            sqlParameters.Add("@StatusParameter", payment.Status, DbType.String);
            sqlParameters.Add("@TransactionIdParameter", payment.TransactionId, DbType.String);
            sqlParameters.Add("@NotesParameter", payment.Notes, DbType.String);

            if (payment.PaymentId > 0)
            {
                sql += ", @PaymentId=@PaymentIdParameter";
                sqlParameters.Add("@PaymentIdParameter", payment.PaymentId, DbType.Int32);
            }

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to upsert payment!");
        }

        [HttpDelete("Payment/{paymentId}")]
        public IActionResult DeletePayment(int paymentId)
        {
            string sql = @"EXEC GymAppSchema.spPayment_Delete 
                @PaymentId=@PaymentIdParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@PaymentIdParameter", paymentId, DbType.Int32);

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to delete payment!");
        }
    }
}

