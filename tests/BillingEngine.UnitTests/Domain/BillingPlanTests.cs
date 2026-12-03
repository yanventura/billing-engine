using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Enums;

namespace BillingEngine.UnitTests.Domain;

/// <summary>
/// Validates domain invariants for recurring BillingPlan creation.
/// </summary>
public sealed class BillingPlanTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(29)]
    [InlineData(31)]
    public void Constructor_WhenBillingDayOutOfRange_ShouldThrowArgumentOutOfRangeException(int invalidDay)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new BillingPlan(Guid.NewGuid(), "Plano Pro", 10000, PaymentMethod.Pix, invalidDay));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Constructor_WhenAmountCentsIsNotPositive_ShouldThrowArgumentOutOfRangeException(long invalidAmount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new BillingPlan(Guid.NewGuid(), "Plano Pro", invalidAmount, PaymentMethod.Boleto, 10));
    }
}