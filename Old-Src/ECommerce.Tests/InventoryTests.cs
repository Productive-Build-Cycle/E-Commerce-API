using ECommerce.Application.DTOs.Cart;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Infrastructure.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests;

// One relational database per test; separate contexts model independent requests.
public sealed class InventoryTests : IDisposable
{
    private readonly string _connectionString = new SqlConnectionStringBuilder
    {
        DataSource = @"(localdb)\MSSQLLocalDB",
        InitialCatalog = $"InventoryTests_{Guid.NewGuid():N}",
        IntegratedSecurity = true,
        TrustServerCertificate = true,
        Pooling = false
    }.ConnectionString;
    private readonly int _userId;
    private readonly int _productId;

    private ApplicationDbContext Open() => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseSqlServer(_connectionString).Options);
    private static DiscountService Discounts(ApplicationDbContext db) => new(new DiscountRepository(db), new UserVoucherRepository(db));
    private static CartService Cart(ApplicationDbContext db) => new(new CartRepository(db), Discounts(db));
    private static CheckoutService Checkout(ApplicationDbContext db) => new(db, Discounts(db), new UserVoucherRepository(db));
    private static ProductService Products(ApplicationDbContext db) => new(new ProductRepository(db));

    public InventoryTests()
    {
        using var db = Open();
        db.Database.EnsureCreated();
        try
        {
            var user = new User { FirstName = "A", LastName = "B", Email = "customer@example.com", PasswordHash = "test" };
            var product = new Product { Category = new Category { Name = "Category", IsActive = true }, Name = "Product", Description = "", Price = 10, StockQuantity = 3, IsActive = true };
            db.AddRange(user, product);
            db.SaveChanges();
            _userId = user.Id;
            _productId = product.Id;
        }
        catch
        {
            db.Database.EnsureDeleted();
            throw;
        }
    }

    public void Dispose()
    {
        using var db = Open();
        db.Database.EnsureDeleted();
    }

    private async Task<CartResponse> Add(int qty)
    {
        using var db = Open();
        return await Cart(db).AddItemAsync(_userId, new AddCartItemRequest { ProductId = _productId, Quantity = qty });
    }

    [Fact]
    public async Task AdminCanRestockAndCustomerSeesCurrentStock()
    {
        using var db = Open();
        var products = Products(db);
        await products.UpdateStockAsync(_productId, 7);
        await Assert.ThrowsAsync<ArgumentException>(() => products.UpdateStockAsync(_productId, -1));
        Assert.Equal(7, (await products.GetCustomerByIdAsync(_productId))!.StockQuantity);
        var error = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE [Products] SET [StockQuantity] = -1 WHERE [Id] = {_productId}"));
        Assert.Equal(547, error.Number);
        Assert.Contains("CK_Products_StockQuantity_NonNegative", error.Message);
    }

    [Fact]
    public async Task CartValidatesMergedAndReplacementQuantitiesWithoutReservingStock()
    {
        var line = Assert.Single((await Add(2)).Items);
        Assert.Equal(CartErrorKind.InsufficientStock, (await Assert.ThrowsAsync<CartBusinessException>(() => Add(2))).ErrorKind);
        using var db = Open();
        var cart = Cart(db);
        Assert.Equal(CartErrorKind.InsufficientStock, (await Assert.ThrowsAsync<CartBusinessException>(() => cart.UpdateItemQuantityAsync(_userId, line.CartItemId, new() { Quantity = 4 }))).ErrorKind);
        await cart.UpdateItemQuantityAsync(_userId, line.CartItemId, new() { Quantity = 3 });
        Assert.Equal(3, (await Products(db).GetCustomerByIdAsync(_productId))!.StockQuantity);
    }

    [Fact]
    public async Task CheckoutConsumesExactStockAndClearsCart()
    {
        await Add(3);
        using (var db = Open()) await Checkout(db).CheckoutAsync(_userId, new());
        using var verify = Open();
        Assert.Equal(0, (await verify.Products.SingleAsync()).StockQuantity);
        Assert.Equal(3, (await verify.OrderItems.SingleAsync()).Quantity);
        Assert.Empty(await verify.CartItems.ToListAsync());
    }

    [Fact]
    public async Task CheckoutCreatesHistoricalOrderAndConsumesValidatedVoucherAtomically()
    {
        await Add(2);

        using (var setup = Open())
        {
            setup.UserVouchers.Add(new UserVoucher
            {
                UserId = _userId,
                Code = "WELCOME",
                Type = DiscountType.Percentage,
                Value = 25m,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                MinimumOrderAmount = 0m,
                MaximumDiscountAmount = 100m,
                IsActive = true
            });
            await setup.SaveChangesAsync();
        }

        CheckoutResponse result;
        using (var db = Open())
            result = await Checkout(db).CheckoutAsync(_userId, new() { DiscountCode = " welcome " });

        Assert.Equal(20m, result.Subtotal);
        Assert.Equal(5m, result.DiscountAmount);
        Assert.Equal(15m, result.FinalTotal);
        Assert.Equal("Pending", result.Status);

        using var verify = Open();
        var order = await verify.Orders.Include(x => x.Items).SingleAsync();
        var item = Assert.Single(order.Items);
        Assert.Equal(_productId, item.ProductId);
        Assert.Equal("Product", item.ProductName);
        Assert.Equal(10m, item.UnitPrice);
        Assert.Equal(2, item.Quantity);
        Assert.True((await verify.UserVouchers.SingleAsync()).IsUsed);
        Assert.Equal(1, (await verify.Products.SingleAsync()).StockQuantity);
        Assert.Empty(await verify.CartItems.ToListAsync());
    }

    [Fact]
    public async Task CheckoutRechecksStockAfterCartWasFilled()
    {
        await Add(3);
        using (var admin = Open()) await Products(admin).UpdateStockAsync(_productId, 2);
        using (var db = Open()) await Assert.ThrowsAsync<ArgumentException>(() => Checkout(db).CheckoutAsync(_userId, new()));
        await AssertUnchangedAfterFailure(2);
    }

    [Fact]
    public async Task CheckoutRejectsAnInvalidCurrentProductPriceWithoutChangingState()
    {
        await Add(1);
        using (var admin = Open())
        {
            var product = await admin.Products.SingleAsync();
            product.Price = 0m;
            await admin.SaveChangesAsync();
        }

        using (var db = Open())
            await Assert.ThrowsAsync<ArgumentException>(() => Checkout(db).CheckoutAsync(_userId, new()));

        using var verify = Open();
        Assert.Equal(3, (await verify.Products.SingleAsync()).StockQuantity);
        Assert.Single(await verify.CartItems.ToListAsync());
        Assert.Empty(await verify.Orders.ToListAsync());
    }

    [Fact]
    public async Task StaleCheckoutCannotOverwriteAnotherStockChange()
    {
        await Add(3);
        using var stale = Open();
        await stale.Products.SingleAsync(); // A request that saw the old stock.
        using (var other = Open()) await Products(other).UpdateStockAsync(_productId, 1);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => Checkout(stale).CheckoutAsync(_userId, new()));
        await AssertUnchangedAfterFailure(1);
    }

    private async Task AssertUnchangedAfterFailure(int stock)
    {
        using var db = Open();
        Assert.Equal(stock, (await db.Products.SingleAsync()).StockQuantity);
        Assert.Equal(3, (await db.CartItems.SingleAsync()).Quantity);
        Assert.Empty(await db.Orders.ToListAsync());
    }
}
