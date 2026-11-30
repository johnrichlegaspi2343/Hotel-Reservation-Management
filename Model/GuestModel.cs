using System.ComponentModel.DataAnnotations.Schema;

namespace Model
{
    public class Guest
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string MiddleName { get; set; } = "";   // optional
        public string LastName { get; set; } = "";
        public string Gender { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public string ContactNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public string EmergencyContactName { get; set; } = "";
        public string EmergencyContactNumber { get; set; } = "";

        // Valid ID ng guest: uri ng ID at ID number lang ang kinukuha
        public string IdType { get; set; } = "";       // hal. National ID, Passport
        public string IdNumber { get; set; } = "";

        public bool IsActive { get; set; } = true;

        // Guest ID na ipinapakita sa screen, hal. GST-001 (galing sa Id)
        [NotMapped]
        public string GuestCode
        {
            get { return "GST-" + Id.ToString("000"); }
        }

        // Hal. "Juan D. Cruz" (walang initial kung walang middle name)
        [NotMapped]
        public string FullName
        {
            get
            {
                if (MiddleName.Trim() == "")
                    return FirstName + " " + LastName;

                return FirstName + " " + MiddleName.Trim().Substring(0, 1).ToUpper() + ". " + LastName;
            }
        }
    }
}