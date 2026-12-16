using ApiProjectCamp.WebApi.Entities;
using FluentValidation;

namespace ApiProjectCamp.WebApi.ValidationRules
{
    public class ProductValidator:AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Product name cannot be empty.");
            RuleFor(x => x.ProductName).MinimumLength(2).WithMessage("Product name must be at least 2 characters long.");
            RuleFor(x => x.ProductName).MaximumLength(100).WithMessage("Product name cannot exceed 100 characters.");

            RuleFor(x => x.ProductPrice).GreaterThan(0).WithMessage("Unit price must be greater than 0.");
            RuleFor(x => x.ProductPrice).LessThanOrEqualTo(10000).WithMessage("Unit price cannot exceed 10000.");

            RuleFor(x => x.ProductDescription).MaximumLength(500).WithMessage("Product description cannot exceed 500 characters.");
        }
    }
}
