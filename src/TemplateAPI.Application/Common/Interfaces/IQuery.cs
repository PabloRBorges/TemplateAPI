using MediatR;

namespace TemplateAPI.Application.Common.Interfaces;

public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
