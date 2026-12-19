using SkeletonApp.Domain.SharedContext.Entities;

namespace SkeletonApp.Domain.UserContext.Entities;

public sealed class Permission : Entity
{
    private Permission() : base(Guid.NewGuid()) { }

    private Permission(Guid id, string code, string description) : base(id)
    {
        Code = code;
        Description = description;
    }

    public string Code { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public static Permission Create(Guid id, string code, string description) => new(id, code, description);
}
