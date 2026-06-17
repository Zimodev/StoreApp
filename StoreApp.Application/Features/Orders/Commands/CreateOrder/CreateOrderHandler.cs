using MediatR;
using StoreApp.Domain.Orders.Entities;
using StoreApp.Domain.Orders.Interfaces;
using StoreApp.Domain.Products.Interfaces;
using StoreApp.Domain.Customers.Interfaces;
using StoreApp.Domain.Common;

namespace StoreApp.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderHandler : IRequestHandler
<CreateOrderCommand, CreateOrderResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateOrderResponse> Handle
    (CreateOrderCommand request,
    CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId);

        if (customer is null)
        {
            throw new Exception("Customer not found");
        }

        var order = new Order(request.CustomerId);

        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);

            if (product is null)
            {
                throw new Exception($"Product {item.ProductId} not found");
            }

            if (product.Stock < item.Quantity)
            {
                throw new Exception("Insufficient stock");
            }

            order.AddItem(productId: product.Id,
            quantity: item.Quantity, unitPrice: product.Price);

            product.DecreaseStock(item.Quantity);
        }

        await _orderRepository.AddAsync(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateOrderResponse(OrderId: order.Id,
        TotalPrice: order.TotalPrice);
    }

}