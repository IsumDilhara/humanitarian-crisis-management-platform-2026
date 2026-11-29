using Npgsql;

namespace HumanitarianCrisis.Api.Data;

/// <summary>
/// Finds PostgreSQL errors anywhere in an exception chain. EF Core's retrying execution strategy
/// wraps transient errors (such as a deadlock victim) in InvalidOperationException or
/// DbUpdateException, so matching only the outer exception type misses them.
/// </summary>
public static class SqlErrors
{
    // PostgreSQL error codes (SQLSTATE)
    // https://www.postgresql.org/docs/current/errcodes-appendix.html
    public const string Deadlock = "40P01";
    public const string LockTimeout = "55P03";
    public const string ForeignKeyViolation = "23503";
    public const string UniqueViolation = "23505";
    public const string NumericOverflow = "22003";

    public static string? SqlState(Exception? exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
            if (current is PostgresException pg) return pg.SqlState;
        return null;
    }

    /// <summary>True when the operation lost a concurrency race and can safely be retried by the user.</summary>
    public static bool IsConcurrencyConflict(Exception exception) =>
        SqlState(exception) is Deadlock or LockTimeout;

    /// <summary>True when a foreign-key constraint was violated.</summary>
    public static bool IsForeignKeyViolation(Exception exception) =>
        SqlState(exception) == ForeignKeyViolation;

    /// <summary>True when a unique constraint was violated.</summary>
    public static bool IsUniqueViolation(Exception exception) =>
        SqlState(exception) == UniqueViolation;

    /// <summary>True when a numeric overflow occurred.</summary>
    public static bool IsNumericOverflow(Exception exception) =>
        SqlState(exception) == NumericOverflow;

    // Keep for backward compatibility with code that calls SqlErrors.Number()
    // Returns null — PostgreSQL uses SQLSTATE strings, not integer error numbers.
    public static int? Number(Exception? exception) => null;
}
