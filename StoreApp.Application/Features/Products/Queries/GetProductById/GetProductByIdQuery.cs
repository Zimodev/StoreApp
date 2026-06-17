using MediatR;

namespace StoreApp.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(int Id) :
IRequest<GetProductByIdResponse>;