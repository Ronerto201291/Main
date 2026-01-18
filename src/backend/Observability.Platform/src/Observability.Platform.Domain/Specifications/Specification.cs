namespace Observability.Platform.Domain.Specifications;

/// <summary>
/// Base para especificaciones (DDD Pattern)
/// </summary>
public abstract class Specification<T>
{
    public Func<T, bool>? Criteria { get; protected set; }
    public List<Func<T, object>> Includes { get; } = new();
    public List<string> IncludeStrings { get; } = new();
    public Func<IEnumerable<T>, IOrderedEnumerable<T>>? OrderBy { get; protected set; }
    public int? Take { get; protected set; }
    public int? Skip { get; protected set; }
    public bool IsPagingEnabled { get; protected set; }

    protected virtual void AddInclude(Func<T, object> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    protected virtual void AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
    }

    protected virtual void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPagingEnabled = true;
    }

    protected virtual void ApplyOrderBy(Func<IEnumerable<T>, IOrderedEnumerable<T>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }
}

/// <summary>
/// Especificación para búsqueda de logs por rango de fechas
/// </summary>
public class LogsByDateRangeSpecification : Specification<object>
{
    public LogsByDateRangeSpecification(DateTime startDate, DateTime endDate, int skip = 0, int take = 100)
    {
        Criteria = log => true; // Implementar con datos reales
        ApplyPaging(skip, take);
    }
}

/// <summary>
/// Especificación para búsqueda de métricas por nombre
/// </summary>
public class MetricsByNameSpecification : Specification<object>
{
    public MetricsByNameSpecification(string name, int skip = 0, int take = 100)
    {
        ApplyPaging(skip, take);
    }
}

/// <summary>
/// Especificación para búsqueda de alertas activas
/// </summary>
public class ActiveAlertsSpecification : Specification<object>
{
    public ActiveAlertsSpecification()
    {
    }
}
