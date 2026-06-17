using MediatR;
using StoreApp.Domain.Customers.Interfaces;
using StoreApp.Domain.Customers.Entities;
using StoreApp.Domain.Common;
using System.Threading;
using System.Threading.Tasks;

namespace StoreApp.Application.Features.Customers.Commands.DeleteCustomer;

public class DeleteCustomerHandler : IRequestHandler
<DeleteCustomerCommand, DeleteCustomerResponse>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCustomerHandler
    (ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }


    public async Task<DeleteCustomerResponse> Handle
    (DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id);

        if(customer is null)
        {
            throw new KeyNotFoundException("Customer not found");
        }

        var hasOrders = await _customerRepository.HasOrdersAsync(request.Id);

        if (hasOrders)
        {
            throw new Exception("Customer has orders");
        }

        _customerRepository.Delete(customer);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeleteCustomerResponse
        (true, "Customer Deleted successfully");

    }
}

