using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public sealed class CheckoutService : ICheckoutService
{
    private readonly ApplicationDbContext _context;
    private readonly IDiscountService _discountService;
    private readonly IUserVoucherRepository _userVoucherRepository;

    public CheckoutService(
        ApplicationDbContext context,
        IDiscountService discountService,
        IUserVoucherRepository userVoucherRepository)
    {
        _context = context;
        _discountService = discountService;
        _userVoucherRepository = userVoucherRepository;
    }

    public async Task<CheckoutResponse> CheckoutAsync(
        int userId,
        CheckoutRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(ct);

        try
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                        .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(c => c.UserId == userId, ct);

            if (cart is null || cart.Items.Count == 0)
                throw new ArgumentException("Your shopping cart is empty.");

            // Validate the cart against the current tracked product data. Stock is checked here
            // even though it was checked when the item was added to the cart.
            foreach (var item in cart.Items)
            {
                var product = item.Product;

                if (product is null ||
                    !product.IsActive ||
                    product.Category is null ||
                    !product.Category.IsActive)
                {
                    throw new ArgumentException(
                        $"Product with ID {item.ProductId} is not available.");
                }

                if (item.Quantity <= 0)
                {
                    throw new ArgumentException("Cart item quantity must be greater than zero.");
                }

                if (product.Price <= 0)
                {
                    throw new ArgumentException(
                        $"Product with ID {item.ProductId} has an invalid price.");
                }

                if (item.Quantity > product.StockQuantity)
                {
                    throw new ArgumentException(
                        $"Insufficient stock for product {product.Name}.");
                }
            }

            // Calculate subtotal using current database prices.
            var subtotal = RoundMoney(cart.Items.Sum(item =>
                item.Product.Price * item.Quantity));

            if (subtotal <= 0)
                throw new ArgumentException("Order subtotal must be greater than zero.");

            decimal discountAmount = 0;
            UserVoucher? voucher = null;

            // Validate and calculate discount again during checkout.
            if (!string.IsNullOrWhiteSpace(request.DiscountCode))
            {
                var discountResult = await _discountService.CalculateAsync(
                    userId,
                    request.DiscountCode,
                    subtotal,
                    ct);

                discountAmount = discountResult.DiscountAmount;

                voucher = await _userVoucherRepository.GetByCodeAsync(
                    NormalizeCode(request.DiscountCode),
                    ct);
            }

            if (discountAmount < 0 || discountAmount > subtotal)
                throw new ArgumentException("Discount amount is invalid.");

            var orderItems = cart.Items
                .Select(item => OrderItem.FromProduct(item.Product, item.Quantity))
                .ToList();

            // Create order with historical product information.
            var order = Order.Place(userId, orderItems, discountAmount);

            _context.Orders.Add(order);

            // Decrease product stock.
            foreach (var item in cart.Items)
            {
                item.Product.ReserveStock(item.Quantity);
            }

            if (voucher is not null)
            {
                voucher.IsUsed = true;
                voucher.UsedAtUtc = DateTime.UtcNow;
            }

            // Persist the order, stock change, voucher consumption, and cart cleanup together.
            _context.CartItems.RemoveRange(cart.Items);

            await _context.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);

            return new CheckoutResponse(
                order.Id,
                order.Subtotal,
                order.DiscountAmount,
                order.FinalTotal,
                order.Status.ToString());
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(ct);

            throw;
        }
    }

    private static string NormalizeCode(string code) =>
        code.Trim().ToUpperInvariant();

    private static decimal RoundMoney(decimal amount) =>
        decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
}
