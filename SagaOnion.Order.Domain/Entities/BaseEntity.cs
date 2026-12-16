using System.ComponentModel.DataAnnotations;

namespace SagaOnion.Order.Domain.Entities;

public abstract class BaseEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public bool IsDeleted { get; set; }

    [Required]
    public DateTime DateCreated { get; set; }

    [Required]
    public DateTime DateModified { get; set; }

    public BaseEntity() => IsDeleted = false;
}
