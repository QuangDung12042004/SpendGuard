// =============================================================================
// File: MoneyTests.cs
// Mục đích: Unit test cho Value Object Money (tiền tệ DECIMAL(18,2) chống sai số dấu phẩy động).
// Tác dụng: Kiểm chứng chuẩn hóa mã tiền tệ, validation và các phép toán bất biến trên Money.
// =============================================================================

using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;
using Xunit;

namespace SpendGuard.UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void Create_NormalizesCurrencyToUppercase()
    {
        var money = Money.Create(150_000m, " vnd ");

        Assert.Equal(150_000m, money.Amount);
        Assert.Equal("VND", money.Currency);
        Assert.Equal("150,000 VND", money.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("US")]
    [InlineData("USDD")]
    [InlineData("12A")]
    public void Create_InvalidCurrency_ThrowsDomainException(string invalidCurrency)
    {
        var ex = Assert.Throws<DomainException>(() => Money.Create(100m, invalidCurrency));
        Assert.Equal("INVALID_CURRENCY", ex.Code);
    }

    [Fact]
    public void ArithmeticAndComparison_SameCurrency_Works()
    {
        var a = Money.Create(100m, "USD");
        var b = Money.Create(40m, "USD");

        Assert.Equal(Money.Create(140m, "USD"), a + b);
        Assert.Equal(Money.Create(60m, "USD"), a - b);
        Assert.Equal(Money.Create(250m, "USD"), a * 2.5m);
        Assert.Equal(Money.Create(-100m, "USD"), -a);
        Assert.True(a > b);
        Assert.True(b < a);
        Assert.Equal("100.00 USD", a.ToString());
    }

    [Fact]
    public void Add_DifferentCurrency_ThrowsDomainException()
    {
        var vnd = Money.Create(100_000m, "VND");
        var usd = Money.Create(10m, "USD");

        var ex = Assert.Throws<DomainException>(() => _ = vnd + usd);
        Assert.Equal("CURRENCY_MISMATCH", ex.Code);
    }
}
