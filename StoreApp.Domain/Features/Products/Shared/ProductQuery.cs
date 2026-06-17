namespace StoreApp.Domain.Products.Shared;

public record ProductQuery
(
    string? Name,
    decimal? MinPrice,
    decimal? MaxPrice,
    int? CategoryId,
    int Page,
    int PageSize,
    bool SortByPriceAsc

);