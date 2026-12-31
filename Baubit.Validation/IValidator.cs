using Baubit.Traceability;

namespace Baubit.Validation
{
    public interface IValidator<T>
    {
        Result Run(T validatable);
    }
}
