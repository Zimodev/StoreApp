using MediatR;
using StoreApp.Domain.Customers.Interfaces;

namespace StoreApp.Application.Features.Customers.Queries.GetCustomerById;

public class GetCustomerByIdHandler : IRequestHandler
<GetCustomerByIdQuery, GetCustomerByIdResponse>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByIdHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }


    public async Task<GetCustomerByIdResponse> Handle
    (GetCustomerByIdQuery request,
    CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id);

        if(customer is null)
        {
            throw new Exception("Customer not found");
        }

        return new GetCustomerByIdResponse(

            customer.Id,
            customer.FullName,
            customer.Email
        );
    }
}