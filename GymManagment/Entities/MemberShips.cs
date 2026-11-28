using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagment.Entities
{
    public class MemberShips; BaseEntity 

    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;
        public int PlanId { get; set; }
        public Plan Plan { get; set; }

    [NotMapped]
    public string Status => StartDate > DateTime.Now ? "UpComing" :
        EndTime > DateTime.Now ? "Active" :
        "Expired";


}
}
