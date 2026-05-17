using System.Collections;
using System.Linq.Expressions;
using System.Reflection;

namespace Grpc.DynamicFilters.Linq.Client
{
    public class GrpcQueryProvider<T> : IAsyncQueryProvider
    {
        private readonly IAsyncQuerySource<T> _asyncQuerySource;
        ExpressionTreeVisitor<T> visitor = new();
        MethodInfo _getScalarAsync;

        public GrpcQueryProvider(IAsyncQuerySource<T> asyncQuerySource)
        {
            this._asyncQuerySource = asyncQuerySource;
            _getScalarAsync = _asyncQuerySource.GetType().GetMethod(nameof(IAsyncQuerySource<>.GetScalarAsync));

        }

        public IQueryable CreateQuery(Expression expression)
        {
            return CreateQuery<object>(expression);
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            if (typeof(T) == typeof(TElement))
                return new GrpcSet<TElement>(this, expression);
            throw new InvalidOperationException($"Return type '{typeof(TElement)}' have to be the same as set type '{typeof(T)}'");
        }

        public object? Execute(Expression expression)
        {

            Type returnType = expression.Type;

            var method = typeof(GrpcQueryProvider<>)
                .GetMethods()
                .First(m => m.Name == nameof(Execute) && m.IsGenericMethod)
                .MakeGenericMethod(returnType);

            try
            {
                return method.Invoke(this, new object[] { expression });
            }
            catch (System.Reflection.TargetInvocationException ex)
            {
                throw ex.InnerException ?? ex;
            }
        }
        public TResult Execute<TResult>(Expression expression)
        {
            var translated = visitor.Translate(expression);
            var resultType = typeof(TResult);
            if (typeof(TResult).IsAssignableTo(typeof(IEnumerable)))
            {
                return (TResult)(object)_asyncQuerySource.GetValuesBlocking(translated);
            }
            return _asyncQuerySource.GetScalarBlocking<TResult>(translated);
        }

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            var translated = visitor.Translate(expression);

            if (typeof(TResult).IsGenericType && typeof(TResult).GetGenericTypeDefinition() == typeof(IAsyncEnumerable<>))
            {
                return (TResult)_asyncQuerySource.GetValuesAsync(translated);
            }
            return (TResult)_getScalarAsync!.MakeGenericMethod(typeof(TResult).GenericTypeArguments!)!.Invoke(_asyncQuerySource!, [translated])!;
        }
    }
}
