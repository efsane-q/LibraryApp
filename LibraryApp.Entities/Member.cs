namespace LibraryApp.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Cədvəldə yoxdur, ComboBox-da göstərmək üçündür
        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
    }
}
