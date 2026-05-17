using System.Reflection;

namespace Grpc.DynamicFilters.Linq.Server.MethodsInfos
{
    static class EnumerableMethodInfos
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
        static EnumerableMethodInfos()
        {
            var enumerableMethods = typeof(Enumerable).GetMethods(BindingFlags.Public | BindingFlags.Static);
            Where = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Where)).First(m =>
            {
                var parameters = m.GetParameters();

                return parameters.Length == 2 &&
                       parameters[1].ParameterType.GenericTypeArguments.Length == 2;
            });

            WhereIndex = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Where)).First(m =>
            {
                var parameters = m.GetParameters();

                return parameters.Length == 2 &&
                       parameters[1].ParameterType.GenericTypeArguments.Length == 3;
            });

            AnyWithPredicate = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Any)).First(m => m.GetParameters().Length == 2);
            Any = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Any)).First(m => m.GetParameters().Length == 1);
            All = enumerableMethods.Where(m => m.Name == nameof(Enumerable.All)).First(m => m.GetParameters().Length == 2);

            FirstOrDefaultWithPredicate = enumerableMethods.Where(m => m.Name == nameof(Enumerable.FirstOrDefault)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));
            FirstOrDefault = enumerableMethods.Where(m => m.Name == nameof(Enumerable.FirstOrDefault)).First(m => m.GetParameters().Length == 1);
            FirstWithPredicate = enumerableMethods.Where(m => m.Name == nameof(Enumerable.First)).First(m => m.GetParameters().Length == 2);
            First = enumerableMethods.Where(m => m.Name == nameof(Enumerable.First)).First(m => m.GetParameters().Length == 1);

            SingleOrDefaultWithPredicate = enumerableMethods.Where(m => m.Name == nameof(Enumerable.SingleOrDefault)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));
            SingleOrDefault = enumerableMethods.Where(m => m.Name == nameof(Enumerable.SingleOrDefault)).First(m => m.GetParameters().Length == 1);
            SingleWithPredicate = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Single)).First(m => m.GetParameters().Length == 2);
            Single = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Single)).First(m => m.GetParameters().Length == 1);
            Skip = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Skip)).First();
            Take = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Take)).First(m => m.GetParameters().Length == 2 && m.GetParameters()[1].ParameterType == typeof(int));
            Count = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Count)).First(m => m.GetParameters().Length == 1);
            CountWithPredicate = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Count)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));

            Order = enumerableMethods.Where(m => m.Name == nameof(Enumerable.Order)).First(m => m.GetParameters().Length == 1);
            OrderDesc = enumerableMethods.Where(m => m.Name == nameof(Enumerable.OrderDescending)).First(m => m.GetParameters().Length == 1);
            OrderBy = enumerableMethods.Where(m => m.Name == nameof(Enumerable.OrderBy)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));
            OrderByDesc = enumerableMethods.Where(m => m.Name == nameof(Enumerable.OrderByDescending)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));
            OrderByThen = enumerableMethods.Where(m => m.Name == nameof(Enumerable.ThenBy)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));
            OrderByDescThen = enumerableMethods.Where(m => m.Name == nameof(Enumerable.ThenByDescending)).First(m => m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType.IsGenericType && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));
        }
    }
}
