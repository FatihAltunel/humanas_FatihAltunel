var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IProfileStore, InMemoryProfileStore>();

var app = builder.Build();

app.MapPost("/profiles", (CreateProfileRequest request, IProfileStore profileStore) =>
{
    var errors = Validate(request);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var name = request.Name!.Trim();
    var headline = request.Headline!.Trim();
    var skills = request.Skills?
        .Select(skill => skill!.Trim())
        .ToArray() ?? [];

    var profile = profileStore.Create(name, headline, skills);
    var response = ToResponse(profile);

    return Results.Created(response.ShareableUrl, response);
});

app.MapGet("/profiles/{id}", (string id, IProfileStore profileStore) =>
{
    var profile = profileStore.GetById(id);

    return profile is null
        ? Results.NotFound(new { message = "Profile not found." })
        : Results.Ok(ToResponse(profile));
});

app.Run();

static Dictionary<string, string[]> Validate(CreateProfileRequest request)
{
    var errors = new Dictionary<string, string[]>();

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        errors["name"] = ["Name is required."];
    }
    else if (request.Name.Trim().Length > 100)
    {
        errors["name"] = ["Name must be 100 characters or fewer."];
    }

    if (string.IsNullOrWhiteSpace(request.Headline))
    {
        errors["headline"] = ["Headline is required."];
    }
    else if (request.Headline.Trim().Length > 200)
    {
        errors["headline"] = ["Headline must be 200 characters or fewer."];
    }

    if (request.Skills is not null)
    {
        for (var index = 0; index < request.Skills.Count; index++)
        {
            var skill = request.Skills[index];
            if (string.IsNullOrWhiteSpace(skill))
            {
                errors[$"skills[{index}]"] = ["A skill cannot be empty."];
            }
            else if (skill.Trim().Length > 50)
            {
                errors[$"skills[{index}]"] = ["A skill must be 50 characters or fewer."];
            }
        }
    }

    return errors;
}

static ProfileResponse ToResponse(Profile profile) => new(
    profile.Id,
    profile.Name,
    profile.Headline,
    profile.Skills,
    $"/profiles/{profile.Id}");
