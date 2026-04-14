using Microsoft.EntityFrameworkCore;
using OsGestor.Application.DTOs;
using OsGestor.Domain.Entities;
using OsGestor.Infrastructure.Data;

namespace OsGestor.Application.Services;

public class CustomerService(AppDbContext db)
{
    public async Task<List<CustomerResponse>> ListAsync(Guid tenantId, string? search)
    {
        var query = db.Customers.Where(c => c.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search) || c.Phone.Contains(search));

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new CustomerResponse(
                c.Id, c.Name, c.Phone, c.Email,
                c.Address, c.City,
                c.ServiceOrders.Count, c.CreatedAt))
            .ToListAsync();
    }

    public async Task<CustomerResponse?> GetAsync(Guid tenantId, Guid id) =>
        await db.Customers
            .Where(c => c.TenantId == tenantId && c.Id == id)
            .Select(c => new CustomerResponse(
                c.Id, c.Name, c.Phone, c.Email,
                c.Address, c.City,
                c.ServiceOrders.Count, c.CreatedAt))
            .FirstOrDefaultAsync();

    public async Task<CustomerResponse> CreateAsync(Guid tenantId, CustomerRequest req)
    {
        var customer = new Customer
        {
            TenantId = tenantId,
            Name = req.Name,
            Phone = req.Phone,
            Email = req.Email,
            Address = req.Address,
            Neighborhood = req.Neighborhood,
            City = req.City,
            Notes = req.Notes
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        return new CustomerResponse(customer.Id, customer.Name, customer.Phone,
            customer.Email, customer.Address, customer.City, 0, customer.CreatedAt);
    }

    public async Task<bool> UpdateAsync(Guid tenantId, Guid id, CustomerRequest req)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == id);

        if (customer is null) return false;

        customer.Name = req.Name;
        customer.Phone = req.Phone;
        customer.Email = req.Email;
        customer.Address = req.Address;
        customer.Neighborhood = req.Neighborhood;
        customer.City = req.City;
        customer.Notes = req.Notes;

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid tenantId, Guid id)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == id);

        if (customer is null) return false;

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
        return true;
    }
}
