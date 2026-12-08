using ErrorOr;

namespace GomixBakery.Application.Errors;

public static class BreadErrors
{
    public static Error BreadNotFound(int id) =>
        Error.NotFound(description: $"A bread with Id {id} has not been found.");
}