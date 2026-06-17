using MediatR;

namespace StoreApp.Application.Features.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    string Name
) : IRequest<CreateCategoryResponse>;