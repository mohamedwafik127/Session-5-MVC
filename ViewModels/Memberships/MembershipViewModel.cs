namespace WebApplication1.ViewModels.Memberships
{
    public class MembershipViewModel
    {
        public int ID { get; set; }
        public int MemberID { get; set; }
        public string MemberName { get; set; } = null!;
        public string PlanName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status => EndDate <= DateTime.Now ? "Expired" : StartDate > DateTime.Now ? "Upcoming" : "Active";
        public int RemainingDays
        {
            get
            {
                var from = StartDate > DateTime.Now ? StartDate : DateTime.Now;
                return Math.Max(0, (int)Math.Ceiling((EndDate - from).TotalDays));
            }
        }

    }
}
