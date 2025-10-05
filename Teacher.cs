namespace DependencyInjection
{
    /// <summary>
    /// Öğretmen sınıfı - IOgretmen interface'ini implement eder
    /// </summary>
    public class Teacher : IOgretmen
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        /// <summary>
        /// Teacher sınıfının constructor'ı
        /// </summary>
        /// <param name="firstName">Öğretmenin adı</param>
        /// <param name="lastName">Öğretmenin soyadı</param>
        public Teacher(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        /// <summary>
        /// Öğretmenin adını ve soyadını döndüren metot
        /// </summary>
        /// <returns>Öğretmenin tam adı</returns>
        public string GetInfo()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
