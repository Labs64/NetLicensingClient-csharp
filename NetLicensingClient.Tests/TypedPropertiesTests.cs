using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

public class TypedPropertiesTests
{
    [Fact]
    public void Typed_properties_read_and_write_the_property_dictionary()
    {
        var transaction = new Transaction { grandTotal = 12.5m, paymentMethod = "PAYPAL" };

        Assert.Equal("12.50", transaction.transactionProperties["grandTotal"]);
        Assert.Equal(12.5m, transaction.grandTotal);
        Assert.Equal("PAYPAL", transaction.paymentMethod);

        transaction.paymentMethod = null;
        Assert.False(transaction.transactionProperties.ContainsKey("paymentMethod"));
        Assert.Null(transaction.dateCreated);

        var license = new License { hidden = true };
        license.licenseProperties["price"] = "10.00";
        Assert.Equal("true", license.licenseProperties["hidden"]);
        Assert.Equal(10m, license.price);

        var token = new Token { expirationTime = new DateTimeOffset(2030, 1, 2, 3, 4, 5, TimeSpan.Zero) };
        Assert.Equal("2030-01-02T03:04:05.000Z", token.tokenProperties["expirationTime"]);
        Assert.Equal(2030, token.expirationTime!.Value.Year);
    }

    [Fact]
    public void Negative_amounts_are_read_back()
    {
        var transaction = new Transaction { discount = -5m };
        transaction.transactionProperties["grandTotal"] = "-12.30";

        Assert.Equal(-5m, transaction.discount);
        Assert.Equal(-12.3m, transaction.grandTotal);
    }

    [Fact]
    public void A_value_of_the_wrong_type_is_reported()
    {
        var transaction = new Transaction();
        transaction.transactionProperties["datecreated"] = "yesterday";

        Assert.Throws<NetLicensingException>(() => transaction.dateCreated);
    }
}
