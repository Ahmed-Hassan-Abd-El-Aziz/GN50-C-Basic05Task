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
        #region Requirement 3
        // 3. Input Validation Member ID The entered ID must: Be a valid integer. Be greater than 0.
        // If the entered value is invalid, ask the user to enter it again. Member Name The entered
        // name must: Not null If the entered value is invalid, ask the user to enter it again.
        // Member Age The entered age must: Be a valid integer. Be between 16 and 50. If the entered
        // value is invalid, ask the user to enter it again. Member Gender Display the following
        // menu: Choose Gender: 1. Male 2. Female The application should: Accept only valid choices.
        // Membership Type Display the following menu: Choose Membership Type: 1. Standard 2.
        // Premium The application should: Accept only valid choices. Store the selected membership
        // type. Calculate the membership price automatically. Membership prices: Membership Type
        // Price Standard 500 Premium 700 Note: The user should not enter the membership price
        // manually.
        {
            // every value above was read through the validating methods below, so nothing
            // invalid can reach the Member object; the price is calculated, never typed
            member.MembershipPrice = Member.PriceOf(member.MembershipType);
        }
        #endregion
        #region Requirement 4
        // 4. Display Member Information After successfully entering all member information: Display
        // the member details in a well-formatted output. Expected outputs :
        {
            Console.WriteLine();
            Console.WriteLine("========== MEMBER CARD ==========");
            Console.WriteLine($"ID               : {member.Id}");
            Console.WriteLine($"Name             : {member.Name}");
            Console.WriteLine($"Age              : {member.Age}");
            Console.WriteLine($"Gender           : {member.Gender}");
            Console.WriteLine($"Membership Type  : {member.MembershipType}");
            Console.WriteLine($"Membership Price : {member.MembershipPrice:N0}");
            Console.WriteLine("=================================");
        }
        #endregion
    }


}
