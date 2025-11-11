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
    public class EquipmentController : ControllerBase
    {
        private readonly DataContextDapper _dapper;
        public EquipmentController(IConfiguration config)
        {
            _dapper = new DataContextDapper(config, "GymConnection");
        }

        [HttpGet("Equipment/{equipmentId}/{status}")]
        public IEnumerable<Equipment> GetEquipment(int equipmentId = 0, string status = "None")
        {
            string sql = @"EXEC GymAppSchema.spEquipment_Get";
            string stringParameters = "";

            DynamicParameters sqlParameters = new DynamicParameters();
            if (equipmentId != 0)
            {
                stringParameters += ", @EquipmentId=@EquipmentIdParameter";
                sqlParameters.Add("@EquipmentIdParameter", equipmentId, DbType.Int32);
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

            return _dapper.LoadDataWithParameters<Equipment>(sql, sqlParameters);
        }

        [HttpPut("UpsertEquipment")]
        public IActionResult UpsertEquipment(Equipment equipment)
        {
            string sql = @"EXEC GymAppSchema.spEquipment_Upsert
                @EquipmentName=@EquipmentNameParameter, 
                @EquipmentType=@EquipmentTypeParameter,
                @Brand=@BrandParameter,
                @SerialNumber=@SerialNumberParameter,
                @PurchaseDate=@PurchaseDateParameter,
                @PurchaseCost=@PurchaseCostParameter,
                @Status=@StatusParameter,
                @Location=@LocationParameter,
                @LastMaintenanceDate=@LastMaintenanceDateParameter,
                @NextMaintenanceDate=@NextMaintenanceDateParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@EquipmentNameParameter", equipment.EquipmentName, DbType.String);
            sqlParameters.Add("@EquipmentTypeParameter", equipment.EquipmentType, DbType.String);
            sqlParameters.Add("@BrandParameter", equipment.Brand, DbType.String);
            sqlParameters.Add("@SerialNumberParameter", equipment.SerialNumber, DbType.String);
            sqlParameters.Add("@PurchaseDateParameter", equipment.PurchaseDate, DbType.DateTime);
            sqlParameters.Add("@PurchaseCostParameter", equipment.PurchaseCost, DbType.Decimal);
            sqlParameters.Add("@StatusParameter", equipment.Status, DbType.String);
            sqlParameters.Add("@LocationParameter", equipment.Location, DbType.String);
            sqlParameters.Add("@LastMaintenanceDateParameter", equipment.LastMaintenanceDate, DbType.DateTime);
            sqlParameters.Add("@NextMaintenanceDateParameter", equipment.NextMaintenanceDate, DbType.DateTime);

            if (equipment.EquipmentId > 0)
            {
                sql += ", @EquipmentId=@EquipmentIdParameter";
                sqlParameters.Add("@EquipmentIdParameter", equipment.EquipmentId, DbType.Int32);
            }

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to upsert equipment!");
        }

        [HttpDelete("Equipment/{equipmentId}")]
        public IActionResult DeleteEquipment(int equipmentId)
        {
            string sql = @"EXEC GymAppSchema.spEquipment_Delete 
                @EquipmentId=@EquipmentIdParameter";

            DynamicParameters sqlParameters = new DynamicParameters();
            sqlParameters.Add("@EquipmentIdParameter", equipmentId, DbType.Int32);

            if (_dapper.ExecuteSqlWithParameters(sql, sqlParameters))
            {
                return Ok();
            }

            throw new Exception("Failed to delete equipment!");
        }
    }
}

