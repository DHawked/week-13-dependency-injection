namespace DependencyInjection
{
    /// <summary>
    /// Sınıf sınıfı - Constructor Injection kullanır
    /// </summary>
    public class ClassRoom
    {
        private readonly IOgretmen _teacher;

        /// <summary>
        /// ClassRoom sınıfının constructor'ı - Dependency Injection ile Teacher nesnesini alır
        /// </summary>
        /// <param name="teacher">IOgretmen interface'ini implement eden nesne</param>
        public ClassRoom(IOgretmen teacher)
        {
            _teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
        }

        /// <summary>
        /// Öğretmenin bilgilerini döndüren metot
        /// Teacher içerisindeki GetInfo() metodunu çağırır
        /// </summary>
        /// <returns>Öğretmenin bilgileri</returns>
        public string GetTeacherInfo()
        {
            return _teacher.GetInfo();
        }
    }
}
