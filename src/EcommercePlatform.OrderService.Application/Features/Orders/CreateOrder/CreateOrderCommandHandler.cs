using EcommercePlatform.Contracts.Events;
using EcommercePlatform.OrderService.Domain.Entities.OrderItems;
using EcommercePlatform.OrderService.Domain.Entities.Orders;
using EcommercePlatform.OrderService.Domain.Interfaces.Repositories;
using MassTransit;
using MediatR;

namespace EcommercePlatform.OrderService.Application.Features.Orders.CreateOrder;

public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderCommandResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderCustomerRepository _customerRepository;
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IOrderCustomerRepository customerRepository,
        IPublishEndpoint publishEndpoint)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<CreateOrderCommandResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Idempotency kontrolü: OrderConfiguration.cs'de IdempotentKey alaný için unique index oluþturuldu. 
        // Bu sayede ayný IdempotentKey ile birden fazla sipariþ oluþturulmasý engellenir. Ekstra kontrole gerek kalmýyor.

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException($"Customer with ID {request.CustomerId} not found.");

        List<OrderItem> orderItems = request.Items
            .Select(i => new OrderItem(i.ProductId, i.Quantity, i.UnitPrice))
            .ToList();

        Order order = new Order(request.CustomerId, orderItems, request.IdempotentKey);

        await _orderRepository.AddAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        var items = order.Items
            .Select(i => new OrderItemMessage(i.Id, i.ProductId, i.Quantity, order.IdempotencyKey))
            .ToList();

        var customerDto = new CustomerDto
        {
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber
        };

        await _publishEndpoint.Publish(new StockDecreaseRequestedEvent(order.Id, items, customerDto), cancellationToken);

        return new CreateOrderCommandResponse(order.Id);
    }
}
