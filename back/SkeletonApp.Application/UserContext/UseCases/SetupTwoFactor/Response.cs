using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.SetupTwoFactor;

public sealed record Response(string Secret, string QrCodeUri) : IQueryResponse;
