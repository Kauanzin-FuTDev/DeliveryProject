namespace Domain.Abstractions.Mediator;

public class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;
    
    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    {
        var handlerType = typeof(IRequestHandler<,>)
            .MakeGenericType(request.GetType(), typeof(TResponse));
        
        var handler = _serviceProvider.GetService(handlerType);
        
        if(handler == null)
            throw new InvalidOperationException($"Handler not found for {request.GetType().Name}");
        
        var method = handlerType.GetMethod("Handle");
        var task = (Task<TResponse>)method.Invoke(handler, new object[] { request });

        return await task;
    }
}