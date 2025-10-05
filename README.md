# Dependency Injection Örneği - C#

Bu proje, C# dilinde Dependency Injection (Bağımlılık Enjeksiyonu) kavramını gösteren pratik bir örnektir.

## Proje Yapısı

### Sınıflar

#### 1. IOgretmen Interface
```csharp
public interface IOgretmen
{
    string FirstName { get; set; }
    string LastName { get; set; }
    string GetInfo();
}
```

#### 2. Teacher Sınıfı
```csharp
public class Teacher : IOgretmen
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    
    public Teacher(string firstName, string lastName)
    public string GetInfo()
}
```

#### 3. ClassRoom Sınıfı
```csharp
public class ClassRoom
{
    private readonly IOgretmen _teacher;
    
    public ClassRoom(IOgretmen teacher) // Constructor Injection
    public string GetTeacherInfo()
}
```

## Dependency Injection Nedir?

Dependency Injection (DI), bir sınıfın ihtiyaç duyduğu bağımlılıkların dışarıdan verilmesi anlamına gelir. Bu yaklaşım:

- **Bağımlılıkları azaltır**: Sınıflar arasındaki sıkı bağlantıları gevşetir
- **Test edilebilirliği artırır**: Mock nesneler kolayca kullanılabilir
- **Esneklik sağlar**: Farklı implementasyonlar kolayca değiştirilebilir
- **Yeniden kullanılabilirlik**: Kod daha modüler hale gelir

## Bu Örnekteki DI Türü: Constructor Injection

ClassRoom sınıfı, Teacher nesnesini constructor parametresi olarak alır:

```csharp
// Teacher nesnesi oluştur
IOgretmen teacher = new Teacher("Ahmet", "Yılmaz");

// ClassRoom nesnesini Teacher ile oluştur (Constructor Injection)
ClassRoom classroom = new ClassRoom(teacher);
```

## Çalıştırma

1. Projeyi derleyin:
   ```bash
   dotnet build
   ```

2. Programı çalıştırın:
   ```bash
   dotnet run
   ```

## Çıktı

```
=== Dependency Injection Örneği ===

Sınıf Öğretmeni Bilgileri:
Öğretmen: Ahmet Yılmaz

=== Dependency Injection Avantajları ===
1. Sınıflar arası bağımlılık azalır
2. Test edilebilirlik artar
3. Kod daha esnek ve yeniden kullanılabilir olur
4. Interface sayesinde farklı Teacher implementasyonları kullanılabilir

Program tamamlandı. Çıkmak için bir tuşa basın...
```

## Avantajlar

1. **Loose Coupling**: ClassRoom sınıfı, Teacher sınıfının concrete implementasyonuna değil, IOgretmen interface'ine bağımlıdır
2. **Testability**: Unit testlerde Teacher yerine mock nesneler kullanılabilir
3. **Flexibility**: Farklı Teacher implementasyonları kolayca değiştirilebilir
4. **Maintainability**: Kod daha temiz ve bakımı kolaydır

## Dosya Yapısı

```
Dependency Injection/
├── IOgretmen.cs          # Teacher interface'i
├── Teacher.cs            # Teacher sınıfı implementasyonu
├── ClassRoom.cs          # ClassRoom sınıfı (DI kullanır)
├── Program.cs            # Ana program
├── DependencyInjection.csproj  # Proje dosyası
└── README.md             # Bu dosya
```
