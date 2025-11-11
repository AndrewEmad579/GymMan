namespace DotnetAPI.Models
{
    public partial class Workout
    {
        public int WorkoutId {get; set;}
        public int MemberId {get; set;}
        public int? TrainerId {get; set;}
        public string WorkoutType {get; set;}
        public string WorkoutName {get; set;}
        public string Description {get; set;}
        public DateTime WorkoutDate {get; set;}
        public int DurationMinutes {get; set;}
        public decimal? CaloriesBurned {get; set;}
        public string Notes {get; set;}
        public DateTime CreatedDate {get; set;}
        public DateTime? UpdatedDate {get; set;}

        public Workout()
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

