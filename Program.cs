namespace GN50_C_Basic05Task;

// Shape required by the instructor's recording: one repository per assignment, each numbered
// requirement inside a #region with the requirement text from the task sheet above it.
internal class Program
{
    #region Requirement 1
    // 1. Create Member Type Create a type named Member that contains the following fields: Id Name
    // Age Gender MembershipType MembershipPrice
    public enum Gender { Male, Female }

    public enum MembershipType { Standard, Premium }

    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public MembershipType MembershipType { get; set; }
        public decimal MembershipPrice { get; set; }

        public static decimal PriceOf(MembershipType type) => type switch
        {
            MembershipType.Standard => 500m,
            MembershipType.Premium => 700m,
            _ => 0m
        };
    }
    #endregion

    static void Main(string[] args)
    {
        Console.WriteLine("Gym Management System - new member registration");
        var member = new Member();
        #region Requirement 2
        // 2. Read Member Information The application should ask the user to enter the following
        // information: Member ID Member Name Member Age Member Gender Membership Type The
        // application must validate each input before moving to the next one.
        {
            member.Id = ReadId();
            member.Name = ReadName();
            member.Age = ReadAge();
            member.Gender = ReadGender();
            member.MembershipType = ReadMembershipType();
        }
        #endregion


}
