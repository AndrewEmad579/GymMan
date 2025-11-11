namespace DotnetAPI.Models
{
    public partial class Equipment
    {
        public int EquipmentId {get; set;}
        public string EquipmentName {get; set;}
        public string EquipmentType {get; set;}
        public string Brand {get; set;}
        public string SerialNumber {get; set;}
        public DateTime PurchaseDate {get; set;}
        public decimal PurchaseCost {get; set;}
        public string Status {get; set;}
        public string Location {get; set;}
        public DateTime LastMaintenanceDate {get; set;}
        public DateTime? NextMaintenanceDate {get; set;}

        public Equipment()
        {
            if (EquipmentName == null)
            {
                EquipmentName = "";
            }
            if (EquipmentType == null)
            {
                EquipmentType = "";
            }
            if (Brand == null)
            {
                Brand = "";
            }
            if (SerialNumber == null)
            {
                SerialNumber = "";
            }
            if (Status == null)
            {
                Status = "";
            }
            if (Location == null)
            {
                Location = "";
            }
        }
    }
}

