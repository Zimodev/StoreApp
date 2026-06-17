using MediatR;
using StoreApp.Domain.Customers.Interfaces;
using StoreApp.Domain.Customers.Entities;
using StoreApp.Domain.Common;
using System.Threading;
using System.Threading.Tasks;

namespace StoreApp.Application.Features.Customers.Commands.UpdateCustomer;

public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand, UpdateCustomerResponse>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }


    public async Task<UpdateCustomerResponse> Handle
(
    UpdateCustomerCommand request,
    CancellationToken cancellationToken
)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id);

        if (customer is null)
        {
            throw new Exception("Customer not found");
        }

        var emailExists = await _customerRepository.EmailExistsAsync(request.Email);

        if (emailExists && customer.Email != request.Email)
        {
            throw new KeyNotFoundException("Email already exists");
        }

        customer.SetFullName(request.FullName);
        customer.SetEmail(request.Email);
        customer.SetPhoneNumber(request.PhoneNumber);

        _customerRepository.Update(customer);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateCustomerResponse(
            customer.Id,
            customer.Email,
            customer.FullName
        );
    }
}