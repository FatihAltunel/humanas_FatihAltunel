public sealed record Profile(
    string Id,
    string Name,
    string Headline,
    IReadOnlyList<string> Skills);

public sealed record CreateProfileRequest(
    string? Name,
    string? Headline,
    IReadOnlyList<string?>? Skills);

public sealed record ProfileResponse(
    string Id,
    string Name,
    string Headline,
    IReadOnlyList<string> Skills,
    string ShareableUrl);
