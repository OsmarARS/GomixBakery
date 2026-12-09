using ErrorOr;

namespace GomixBakery.Application.Errors;

public static class CategoryErrors
{
    public static Error CategoryNotFound(int id) =>
        Error.NotFound(description: $"A Category with Id {id} has not been found.");
}