using System;

namespace DependencyInjection
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Dependency Injection Örneği ===\n");

            // Teacher nesnesi oluştur
            IOgretmen teacher = new Teacher("Ahmet", "Yılmaz");
            
            // ClassRoom nesnesini Teacher ile oluştur (Constructor Injection)
            ClassRoom classroom = new ClassRoom(teacher);

            // Öğretmen bilgilerini ekrana yazdır
            Console.WriteLine("Sınıf Öğretmeni Bilgileri:");
            Console.WriteLine($"Öğretmen: {classroom.GetTeacherInfo()}");
            
            Console.WriteLine("\n=== Dependency Injection Avantajları ===");
            Console.WriteLine("1. Sınıflar arası bağımlılık azalır");
            Console.WriteLine("2. Test edilebilirlik artar");
            Console.WriteLine("3. Kod daha esnek ve yeniden kullanılabilir olur");
            Console.WriteLine("4. Interface sayesinde farklı Teacher implementasyonları kullanılabilir");

            Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}