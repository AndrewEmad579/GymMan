namespace DotnetAPI.Dtos
{
    public partial class WorkoutForCreationDto
    {
        public string WorkoutType {get; set;}
        public string WorkoutName {get; set;}
        public string Description {get; set;}
        public DateTime WorkoutDate {get; set;}
        public int DurationMinutes {get; set;}
        public decimal? CaloriesBurned {get; set;}
        public string Notes {get; set;}
        public int? TrainerId {get; set;}

        public WorkoutForCreationDto()
        {
            if (WorkoutType == null)
            {
                WorkoutType = "";
            }
            if (WorkoutName == null)
            {
                WorkoutName = "";
            }
            if (Description == null)
            {
                Description = "";
            }
            if (Notes == null)
            {
                Notes = "";
            }
        }
    }
}

