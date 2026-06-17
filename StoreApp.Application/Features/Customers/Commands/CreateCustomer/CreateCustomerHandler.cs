using MediatR;
using StoreApp.Domain.Customers.Interfaces;
using StoreApp.Domain.Customers.Entities;
using StoreApp.Domain.Common;


namespace StoreApp.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerHandler : IRequestHandler
<CreateCustomerCommand, CreateCustomerResponse>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerHandler(ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateCustomerResponse> Handle
    (CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var emailExists = await _customerRepository.EmailExistsAsync(request.Email);
        if (emailExists)
        {
            throw new InvalidOperationException("Email is duplicated");
        }

        var customer = new Customer(
    fullName: request.FullName,
    phoneNumber: request.PhoneNumber,
    email: request.Email);

        await _customerRepository.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new CreateCustomerResponse
        (customer.Id, customer.FullName, customer.Email);

        return response;
    }

}