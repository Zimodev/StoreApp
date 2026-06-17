using MediatR;
using StoreApp.Domain.Common.Shared;
using StoreApp.Domain.Customers.Entities;
using StoreApp.Domain.Customers.Interfaces;
using StoreApp.Domain.Customers.Shared;

namespace StoreApp.Application.Features.Customers.Queries.GetCustomerList;

public class GetCustomerListHandler : IRequestHandler<GetCustomerListQuery,
PagedResult<GetCustomerListResponse>>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerListHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }


    public async Task<PagedResult<GetCustomerListResponse>> Handle
    (GetCustomerListQuery request,
    CancellationToken cancellationToken)
    {

        var customerQuery = new CustomerQuery(

            Page: request.Page,
            PageSize: request.PageSize,
            Search: request.Search
        );

        var customers = await _customerRepository.GetPagedAsync(customerQuery);


        var items = customers.Items.Select(c =>
        new GetCustomerListResponse(
            c.Id,
            c.FullName,
            c.Email
        )
        ).ToList();

        return new PagedResult<GetCustomerListResponse>(
            items,
            customers.TotalCount
        );


    }
}