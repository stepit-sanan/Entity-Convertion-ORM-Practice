namespace Entity_Convertion_Practice.Services.Abstract;

internal interface IService<T>
{
    void Add(T item);
    void AddAll(ICollection<T> items);
    ICollection<T> GetAll();

    void SaveChanges();
    void Load();
}
