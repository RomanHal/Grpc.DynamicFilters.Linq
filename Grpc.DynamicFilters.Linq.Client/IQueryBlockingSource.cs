namespace Grpc.DynamicFilters.Linq.Client
{
    public interface IQueryBlockingSource<T>
    {
        IEnumerable<T> GetValuesBlocking(ExpressionNode node);
        V GetScalarBlocking<V>(ExpressionNode node);
    }
}
