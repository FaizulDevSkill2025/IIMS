using FluentValidation;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TaskManagement.Web.Controllers;

internal static class ValidationExtensions
{
    /// <summary>Runs the validator and copies its errors to the model state. Returns true when there are none.</summary>
    public static async Task<bool> ValidateAsync<T>(
        this ModelStateDictionary modelState, IValidator<T> validator, T request, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        foreach (var error in result.Errors)
        {
            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }

        return modelState.IsValid;
    }
}
