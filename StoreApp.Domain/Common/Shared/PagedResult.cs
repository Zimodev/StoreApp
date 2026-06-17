namespace StoreApp.Domain.Common.Shared;

public record PagedResult<T> (List<T> Items, int TotalCount);