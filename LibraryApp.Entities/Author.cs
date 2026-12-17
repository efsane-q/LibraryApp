namespace LibraryApp.Entities
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Cədvəldə yoxdur, ComboBox-da göstərmək üçündür
        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
    }
}
