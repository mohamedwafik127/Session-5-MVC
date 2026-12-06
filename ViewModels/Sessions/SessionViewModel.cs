using System.Globalization;

namespace WebApplication1.ViewModels.Sessions
{
    public class SessionViewModel
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public int ID { get; set; }
        public string Description { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status =>
            EndDate <= DateTime.Now ? "Completed" :
            StartDate > DateTime.Now ? "Upcoming" : "Ongoing";

        public string Duration
        {
            get
            {
                var d = EndDate - StartDate;
                return $"{(int)d.TotalHours}h {d.Minutes:00}m";
            }
        }
        public string TimeRange => $"{StartDate.ToString("hh:mm tt", Inv)} - {EndDate.ToString("hh:mm tt", Inv)}";
        public string MonthText => StartDate.ToString("MMM", Inv);
        public string MonthYearText => StartDate.ToString("MMM yyyy", Inv);
        public string FullDate => StartDate.ToString("dddd, d MMMM yyyy", Inv);
        public string EndText => EndDate.ToString("d MMM, hh:mm tt", Inv);
    }
}
