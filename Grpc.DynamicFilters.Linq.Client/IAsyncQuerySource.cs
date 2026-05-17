namespace Grpc.DynamicFilters.Linq.Client
{
    public interface IAsyncQuerySource<T> : IQueryBlockingSource<T>
    {
        IAsyncEnumerable<T> GetValuesAsync(ExpressionNode node);
        Task<V> GetScalarAsync<V>(ExpressionNode node);
    }
}
