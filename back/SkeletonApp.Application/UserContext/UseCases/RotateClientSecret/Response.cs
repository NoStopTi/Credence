using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.RotateClientSecret;

/// <summary>Como na criação, o secret em texto puro só aparece nesta resposta — depois, só o hash existe.</summary>
public sealed record Response(Guid Id, string ClientId, string ClientSecret, string Name) : ICommandResponse;
