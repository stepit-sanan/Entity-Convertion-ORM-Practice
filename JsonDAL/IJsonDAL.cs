namespace Entity_Convertion_Practice.JsonDAL;

internal interface IJsonDAL<T>
{
    void SaveChanges(ICollection<T>? items);
    ICollection<T>? Load();
}
