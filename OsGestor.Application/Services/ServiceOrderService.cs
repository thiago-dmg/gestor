using Microsoft.EntityFrameworkCore;
using OsGestor.Application.DTOs;
using OsGestor.Domain.Entities;
using OsGestor.Infrastructure.Data;

namespace OsGestor.Application.Services;

public class ServiceOrderService(AppDbContext db)
{
    public async Task<List<ServiceOrderResponse>> ListAsync(Guid tenantId, string? status, string? search)
    {
        var query = db.ServiceOrders
            .Include(o => o.Customer)
            .Where(o => o.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<OrderStatus>(status, true, out var statusEnum))
            query = query.Where(o => o.Status == statusEnum);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(o =>
                o.Customer.Name.Contains(search) ||
                o.Description.Contains(search) ||
                o.Number.ToString().Contains(search));

        var list = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        return list.Select(MapToResponse).ToList();
    }

    public async Task<ServiceOrderResponse?> GetAsync(Guid tenantId, Guid id)
    {
        var order = await db.ServiceOrders
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.TenantId == tenantId && o.Id == id);

        return order is null ? null : MapToResponse(order);
    }

    public async Task<ServiceOrderResponse> CreateAsync(Guid tenantId, ServiceOrderRequest req)
    {
        var nextNumber = await db.ServiceOrders
            .Where(o => o.TenantId == tenantId)
            .MaxAsync(o => (int?)o.Number) ?? 0;

        var customer = await db.Customers
            .FirstAsync(c => c.TenantId == tenantId && c.Id == req.CustomerId);

        var order = new ServiceOrder
        {
            TenantId = tenantId,
            CustomerId = req.CustomerId,
            Number = nextNumber + 1,
            Description = req.Description,
            Diagnosis = req.Diagnosis,
            QuotedAmount = req.QuotedAmount,
            Notes = req.Notes
        };

        db.ServiceOrders.Add(order);
        await db.SaveChangesAsync();

        order.Customer = customer;
        return MapToResponse(order);
    }

    public async Task<bool> UpdateAsync(Guid tenantId, Guid id, ServiceOrderUpdateRequest req)
    {
        var order = await db.ServiceOrders
            .FirstOrDefaultAsync(o => o.TenantId == tenantId && o.Id == id);

        if (order is null) return false;

        if (req.Description is not null) order.Description = req.Description;
        if (req.Diagnosis is not null) order.Diagnosis = req.Diagnosis;
        if (req.QuotedAmount is not null) order.QuotedAmount = req.QuotedAmount;
        if (req.FinalAmount is not null) order.FinalAmount = req.FinalAmount;
        if (req.PhotoUrl is not null) order.PhotoUrl = req.PhotoUrl;
        if (req.Notes is not null) order.Notes = req.Notes;

        if (req.Status is not null && Enum.TryParse<OrderStatus>(req.Status, true, out var newStatus))
        {
            order.Status = newStatus;
            if (newStatus == OrderStatus.Completed)
                order.CompletedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<DashboardResponse> DashboardAsync(Guid tenantId)
    {
        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

        var orders = await db.ServiceOrders
            .Include(o => o.Customer)
            .Where(o => o.TenantId == tenantId)
            .ToListAsync();

        var recent = orders
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .Select(MapToResponse)
            .ToList();

        return new DashboardResponse(
            TotalOpen: orders.Count(o => o.Status == OrderStatus.Open),
            TotalInProgress: orders.Count(o => o.Status == OrderStatus.InProgress),
            TotalCompleted: orders.Count(o => o.Status == OrderStatus.Completed),
            PendingRevenue: orders
                .Where(o => o.Status != OrderStatus.Completed && o.QuotedAmount.HasValue)
                .Sum(o => o.QuotedAmount ?? 0),
            MonthRevenue: orders
                .Where(o => o.Status == OrderStatus.Completed &&
                            o.CompletedAt >= startOfMonth &&
                            o.FinalAmount.HasValue)
                .Sum(o => o.FinalAmount ?? 0),
            RecentOrders: recent);
    }

    private static ServiceOrderResponse MapToResponse(ServiceOrder order)
    {
        var phone = order.Customer.Phone
            .Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
        if (!phone.StartsWith("55")) phone = "55" + phone;

        var msg = Uri.EscapeDataString(
            $"Hello {order.Customer.Name}! Here is your Service Order #{order.Number:D4}.\n" +
            $"Service: {order.Description}\n" +
            (order.FinalAmount.HasValue ? $"Amount: R$ {order.FinalAmount:N2}\n" :
             order.QuotedAmount.HasValue ? $"Quote: R$ {order.QuotedAmount:N2}\n" : "") +
            $"Status: {order.Status}");

        return new ServiceOrderResponse(
            order.Id, order.Number,
            order.Customer.Name, order.Customer.Phone,
            order.Description, order.Diagnosis,
            order.Status.ToString(),
            order.QuotedAmount, order.FinalAmount,
            order.PhotoUrl, order.CreatedAt, order.CompletedAt,
            $"https://wa.me/{phone}?text={msg}");
    }
}
