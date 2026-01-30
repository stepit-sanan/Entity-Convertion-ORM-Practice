namespace Entity_Convertion_Practice.Models.Abstract;

internal abstract class BaseEntity
{
    public Guid ID { get; set; }

    public BaseEntity()
    {
        ID = Guid.NewGuid();
    }
}
