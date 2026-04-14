namespace OsGestor.Application.DTOs;

// Auth
public record RegisterRequest(string Name, string Email, string Password, string Phone);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Name, string Email);

// Customer
public record CustomerRequest(
    string Name,
    string Phone,
    string? Email,
    string? Address,
    string? Neighborhood,
    string? City,
    string? Notes);

public record CustomerResponse(
    Guid Id,
    string Name,
    string Phone,
    string? Email,
    string? Address,
    string? City,
    int TotalOrders,
    DateTime CreatedAt);

// Service Order
public record ServiceOrderRequest(
    Guid CustomerId,
    string Description,
    string? Diagnosis,
    decimal? QuotedAmount,
    string? Notes);

public record ServiceOrderUpdateRequest(
    string? Description,
    string? Diagnosis,
    string? Status,
    decimal? QuotedAmount,
    decimal? FinalAmount,
    string? PhotoUrl,
    string? Notes);

public record ServiceOrderResponse(
    Guid Id,
    int Number,
    string CustomerName,
    string CustomerPhone,
    string Description,
    string? Diagnosis,
    string Status,
    decimal? QuotedAmount,
    decimal? FinalAmount,
    string? PhotoUrl,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    string WhatsAppLink);

// Dashboard
public record DashboardResponse(
    int TotalOpen,
    int TotalInProgress,
    int TotalCompleted,
    decimal PendingRevenue,
    decimal MonthRevenue,
    List<ServiceOrderResponse> RecentOrders);
