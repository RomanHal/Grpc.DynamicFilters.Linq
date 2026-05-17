using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Grpc.DynamicFilters.Linq.Client
{

    public class GrpcSet<T> : IQueryable<T>,IOrderedQueryable<T>
    {
        public GrpcSet(IAsyncQueryProvider asyncQueryProvider)
        {
            Provider = asyncQueryProvider; //new GrpcQueryProvider<T>(asyncQuerySource);
            Expression = Expression.Constant(this);
        }

        public GrpcSet(IAsyncQueryProvider asyncQueryProvider, Expression expression)
        {
            Provider = asyncQueryProvider; //new GrpcQueryProvider<T>(asyncQuerySource);
            Expression = expression;
        }

        public Type ElementType => typeof(T);

        public Expression? Expression { get; set; }

        public IQueryProvider Provider { get; }

        public IEnumerator<T> GetEnumerator()
        {
            return Provider.Execute<IEnumerable<T>>(Expression ?? throw new NullReferenceException("Expression cannot be null")).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
