using System.Data;
using BillingEngine.Application.Contracts;
using BillingEngine.Application.Interfaces;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace BillingEngine.Infrastructure.Persistence.Repositories;

/// <summary>
/// Executes read-only batch queries against PostgreSQL using Dapper to avoid EF Core tracking overhead.
/// </summary>
public sealed class InvoiceReadRepository : IInvoiceReadRepository
{
    private readonly string _connectionString;

    static InvoiceReadRepository()
    {
        SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
    }

    public InvoiceReadRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
    }

    public async Task<IReadOnlyList<DueInvoiceDto>> GetInvoicesForReminderAsync(
        DateOnly referenceDate,
        int daysAhead,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                i.id           AS InvoiceId,
                i.customer_id  AS CustomerId,
                c.name         AS CustomerName,
                c.email        AS CustomerEmail,
                i.amount_cents AS AmountCents,
                i.due_date     AS DueDate,
                i.status       AS Status
            FROM invoices i
            INNER JOIN customers c ON c.id = i.customer_id
            WHERE i.status IN (1, 2)
              AND i.due_date <= @LimitDate
            ORDER BY i.due_date ASC;
            """;

        await using var connection = new NpgsqlConnection(_connectionString);
        var command = new CommandDefinition(
            sql,
            new { LimitDate = referenceDate.AddDays(daysAhead) },
            cancellationToken: cancellationToken);

        var result = await connection.QueryAsync<DueInvoiceDto>(command);
        return result.AsList();
    }

    private sealed class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
    {
        public override void SetValue(IDbDataParameter parameter, DateOnly value)
        {
            parameter.DbType = DbType.Date;
            parameter.Value = value;
        }

        public override DateOnly Parse(object value) => value switch
        {
            DateOnly dateOnly => dateOnly,
            DateTime dateTime => DateOnly.FromDateTime(dateTime),
            _ => throw new InvalidCastException($"Cannot convert {value.GetType().Name} to DateOnly.")
        };
    }
}