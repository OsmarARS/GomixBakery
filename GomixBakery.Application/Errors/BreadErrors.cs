using ErrorOr;

namespace GomixBakery.Application.Errors;

public static class BreadErrors
{
    public static Error BreadNotFound(int id) =>
        Error.NotFound(description: $"A bread with Id {id} has not been found.");

    public static Error CategoryNotFound(int id) =>
        Error.Validation(description: $"Category with Id {id} does not exist.");

    public static Error BreadStatusNotModified(int id)
        => Error.Conflict(description: $"Bread status with Id {id} could not be modified. Try again later.");
}