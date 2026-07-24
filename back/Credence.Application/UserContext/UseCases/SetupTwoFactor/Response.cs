using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.SetupTwoFactor;

public sealed record Response(string Secret, string QrCodeUri) : IQueryResponse;
