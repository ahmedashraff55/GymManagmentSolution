namespace GymManagment.Entities
{
    public class Member : GymUser
    {
        
        public string? Photo { get; set; }

        //RelationShip
        public ICollection<Member> MemberSubscription { get; set; } = default!;
    }
}
