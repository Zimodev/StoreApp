namespace StoreApp.Domain.Categories.Shared;

public record CategoryQuery(

    int Page = 1,
    int PageSize = 10

);