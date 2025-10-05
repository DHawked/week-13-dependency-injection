namespace DependencyInjection
{
    /// <summary>
    /// Öğretmen sınıfı için temel interface
    /// </summary>
    public interface IOgretmen
    {
        string FirstName { get; set; }
        string LastName { get; set; }
        string GetInfo();
    }
}
