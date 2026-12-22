namespace Kafproperties.Domain.Entities.Common
{
    public interface IOrderedEntity
    {
        int Id { get; }
        int DisplayOrder { get; set; }
        bool IsActive { get; set; }
    }
}
