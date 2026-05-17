using System.Linq.Expressions;
using System.Reflection;

namespace Grpc.DynamicFilters.Linq.Server.MethodsInfos
{
    static class QueryableMethodInfos
    {
        public static MethodInfo Where { get; }
        public static MethodInfo WhereIndex { get; }

        public static MethodInfo All { get; }

        public static MethodInfo Any { get; }
        public static MethodInfo AnyWithPredicate { get; }

        public static MethodInfo FirstOrDefault { get; }
        public static MethodInfo FirstOrDefaultWithPredicate { get; }

        public static MethodInfo First { get; }
        public static MethodInfo FirstWithPredicate { get; }

        public static MethodInfo SingleOrDefault { get; }
        public static MethodInfo SingleOrDefaultWithPredicate { get; }

        public static MethodInfo Single { get; }
        public static MethodInfo SingleWithPredicate { get; }

        public static MethodInfo Skip { get; }
        public static MethodInfo Take { get; }

        public static MethodInfo Count { get; }
        public static MethodInfo CountWithPredicate { get; }


        public static MethodInfo Order { get; }
        public static MethodInfo OrderDesc { get; }
        public static MethodInfo OrderBy { get; }
        public static MethodInfo OrderByDesc { get; }
        public static MethodInfo OrderByThen { get; }
        public static MethodInfo OrderByDescThen { get; }

        static QueryableMethodInfos()
        {
            var queryableMethods = typeof(Queryable).GetMethods(BindingFlags.Public | BindingFlags.Static);
            Where = queryableMethods.Where(m => m.Name == nameof(Queryable.Where)).First(m =>
            {
                var parameters = m.GetParameters();

                return parameters.Length == 2 &&
                       parameters[1].ParameterType.GenericTypeArguments.Length == 1
                       && parameters[1].ParameterType.GenericTypeArguments.Single().GenericTypeArguments.Length == 2;
            });

            WhereIndex = queryableMethods.Where(m => m.Name == nameof(Queryable.Where)).First(m =>
            {
                var parameters = m.GetParameters();

                return parameters.Length == 2 &&
                       parameters[1].ParameterType.GenericTypeArguments.Length == 1
                       && parameters[1].ParameterType.GenericTypeArguments.Single().GenericTypeArguments.Length == 3;
            });

            AnyWithPredicate = queryableMethods.Where(m => m.Name == nameof(Queryable.Any)).First(m => m.GetParameters().Length == 2);
            Any = queryableMethods.Where(m => m.Name == nameof(Queryable.Any)).First(m => m.GetParameters().Length == 1);
            All = queryableMethods.Where(m => m.Name == nameof(Queryable.All)).First(m => m.GetParameters().Length == 2);

            FirstOrDefaultWithPredicate = queryableMethods.Where(m => m.Name == nameof(Queryable.FirstOrDefault)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>));
            FirstOrDefault = queryableMethods.Where(m => m.Name == nameof(Queryable.FirstOrDefault)).First(m => m.GetParameters().Length == 1);
            FirstWithPredicate = queryableMethods.Where(m => m.Name == nameof(Queryable.First)).First(m => m.GetParameters().Length == 2);
            First = queryableMethods.Where(m => m.Name == nameof(Queryable.First)).First(m => m.GetParameters().Length == 1);

            SingleOrDefaultWithPredicate = queryableMethods.Where(m => m.Name == nameof(Queryable.SingleOrDefault)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>));
            SingleOrDefault = queryableMethods.Where(m => m.Name == nameof(Queryable.SingleOrDefault)).First(m => m.GetParameters().Length == 1);
            SingleWithPredicate = queryableMethods.Where(m => m.Name == nameof(Queryable.Single)).First(m => m.GetParameters().Length == 2);
            Single = queryableMethods.Where(m => m.Name == nameof(Queryable.Single)).First(m => m.GetParameters().Length == 1);
            Skip = queryableMethods.Where(m => m.Name == nameof(Queryable.Skip)).First();
            Take = queryableMethods.Where(m => m.Name == nameof(Queryable.Take)).First(m => m.GetParameters().Length == 2 && m.GetParameters()[1].ParameterType == typeof(int));
            Count = queryableMethods.Where(m => m.Name == nameof(Queryable.Count)).First(m => m.GetParameters().Length == 1);
            CountWithPredicate = queryableMethods.Where(m => m.Name == nameof(Queryable.Count)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>));

            Order = queryableMethods.Where(m => m.Name == nameof(Queryable.Order)).First(m => m.GetParameters().Length == 1);
            OrderDesc = queryableMethods.Where(m => m.Name == nameof(Queryable.Order)).First(m => m.GetParameters().Length == 1);
            OrderBy = queryableMethods.Where(m => m.Name == nameof(Queryable.OrderBy)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>));
            OrderByDesc = queryableMethods.Where(m => m.Name == nameof(Queryable.OrderByDescending)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>));
            OrderByThen = queryableMethods.Where(m => m.Name == nameof(Queryable.ThenBy)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>));
            OrderByDescThen = queryableMethods.Where(m => m.Name == nameof(Queryable.ThenByDescending)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>));
        }
    }
}
