using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Grpc.DynamicFilters.Linq.Server.MethodsInfos
{
    public class MethodInfoValueToMethodInfoConverter
    {
        public static void RegisterCustomMethods(KeyValuePair<string, MethodInfo>[] customMethods)
        {
            foreach (var customMethod in customMethods)
            {
                _customCache.TryAdd(customMethod.Key, customMethod.Value);
            }
        }

        private static readonly ConcurrentDictionary<string, MethodInfo> _customCache = new();
        private readonly ConcurrentDictionary<(Type, MethodInfoValue.Types.MethodName, int), MethodInfo> _specializedCache = new();
        private readonly ConcurrentDictionary<(Type, Type, MethodInfoValue.Types.MethodName, int), MethodInfo> _orderCache = new();
        static MethodInfoValueToMethodInfoConverter()
        {


        }
        public System.Reflection.MethodInfo GetMethodInfo(MethodInfoValue methodInfo, Expression? instanceExpression, Expression[] parameterExpressions)
        {
            return methodInfo.Method switch
            {
                MethodInfoValue.Types.MethodName.Unknown => GetCustomMethod(methodInfo.CustomName),
                MethodInfoValue.Types.MethodName.ToUpper => StringMethodInfos.StringToUpper,
                MethodInfoValue.Types.MethodName.ToLower => StringMethodInfos.StringToLower,
                MethodInfoValue.Types.MethodName.Contains => StringMethodInfos.StringContains,
                MethodInfoValue.Types.MethodName.StartsWith => StringMethodInfos.StringStartsWith,
                MethodInfoValue.Types.MethodName.EndsWith => StringMethodInfos.StringEndsWith,
                MethodInfoValue.Types.MethodName.IsNullOrEmpty => StringMethodInfos.StringIsNullOrEmpty,
                MethodInfoValue.Types.MethodName.All => GetAllMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.Any => GetAnyMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.FirstOrDefault => GetFirstOrDefaultMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.First => GetFirstMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.SingleOrDefault => GetSingleOrDefaultMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.Single => GetSingleMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.Where => GetWhereMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.Skip => GetSkipMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.Take => GetTakeMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.Count => GetCountMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.Order => GetOrderMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.OrderDesc => GetOrderDescMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.OrderThen => GetOrderThenMethodInfo(parameterExpressions),
                MethodInfoValue.Types.MethodName.OrderDescThen => GetOrderDescThenMethodInfo(parameterExpressions),
                _ => throw new NotSupportedException($"Method with value {methodInfo.Method} not supported")
            } ?? throw new NotSupportedException($"Method with value {methodInfo.Method} not supported");
        }

        private MethodInfo? GetSingleMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.Single, QueryableMethodInfos.Single,
                EnumerableMethodInfos.Single, QueryableMethodInfos.SingleWithPredicate, EnumerableMethodInfos.SingleWithPredicate);

        private MethodInfo? GetSingleOrDefaultMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.SingleOrDefault, QueryableMethodInfos.SingleOrDefault,
                EnumerableMethodInfos.SingleOrDefault, QueryableMethodInfos.SingleOrDefaultWithPredicate, EnumerableMethodInfos.SingleOrDefaultWithPredicate);

        private MethodInfo? GetFirstMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.First, QueryableMethodInfos.First,
                EnumerableMethodInfos.First, QueryableMethodInfos.FirstWithPredicate, EnumerableMethodInfos.FirstWithPredicate);


        private MethodInfo? GetFirstOrDefaultMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.FirstOrDefault, QueryableMethodInfos.FirstOrDefault,
                EnumerableMethodInfos.FirstOrDefault, QueryableMethodInfos.FirstOrDefaultWithPredicate, EnumerableMethodInfos.FirstOrDefaultWithPredicate);

        private MethodInfo? GetAnyMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.Any, QueryableMethodInfos.Any,
                EnumerableMethodInfos.Any, QueryableMethodInfos.AnyWithPredicate, EnumerableMethodInfos.AnyWithPredicate);

        private MethodInfo? GetCountMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.Count, QueryableMethodInfos.Count,
                EnumerableMethodInfos.Count, QueryableMethodInfos.CountWithPredicate, EnumerableMethodInfos.CountWithPredicate);

        private MethodInfo? GetOrderMethodInfo(Expression[] parameterExpressions) => GetOrderMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.Order, QueryableMethodInfos.Order,
                EnumerableMethodInfos.Order, QueryableMethodInfos.OrderBy, EnumerableMethodInfos.OrderBy);

        private MethodInfo? GetOrderDescMethodInfo(Expression[] parameterExpressions) => GetOrderMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.OrderDesc, QueryableMethodInfos.OrderDesc,
                EnumerableMethodInfos.OrderDesc, QueryableMethodInfos.OrderByDesc, EnumerableMethodInfos.OrderByDesc);
        private MethodInfo? GetOrderThenMethodInfo(Expression[] parameterExpressions) => GetOrderPredicateMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.OrderThen, QueryableMethodInfos.OrderByThen, EnumerableMethodInfos.OrderByThen);
        private MethodInfo? GetOrderDescThenMethodInfo(Expression[] parameterExpressions) => GetOrderPredicateMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.OrderDescThen, QueryableMethodInfos.OrderByDescThen, EnumerableMethodInfos.OrderByDescThen);
        private MethodInfo GetAllMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.All, QueryableMethodInfos.All, EnumerableMethodInfos.All);

        private MethodInfo GetSkipMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.Skip, QueryableMethodInfos.Skip, EnumerableMethodInfos.Skip);


        private MethodInfo GetTakeMethodInfo(Expression[] parameterExpressions) => GetMethodInfo(parameterExpressions, MethodInfoValue.Types.MethodName.Take, QueryableMethodInfos.Take, EnumerableMethodInfos.Take);

        private MethodInfo GetMethodInfo(Expression[] parameterExpressions, MethodInfoValue.Types.MethodName methodName, MethodInfo methodQueryable,
            MethodInfo methodEnumerable)
        {
            bool isQueryable = typeof(IQueryable).IsAssignableFrom(parameterExpressions[0].Type);
            return _specializedCache.GetOrAdd((parameterExpressions[0].Type.GenericTypeArguments.First(), methodName, isQueryable ? 1 : 2),
                (isQueryable ? methodQueryable : methodEnumerable).MakeGenericMethod(parameterExpressions[0].Type.GenericTypeArguments));
        }

        private System.Reflection.MethodInfo? GetMethodInfo(Expression[] parameterExpressions, MethodInfoValue.Types.MethodName methodName, MethodInfo oneParamMethodQueryable,
            MethodInfo oneParamMethodEnumerable, MethodInfo twoParamMethodQueryable, MethodInfo twoParamMethodEnumerable)
        {
            bool isQueryable = typeof(IQueryable).IsAssignableFrom(parameterExpressions[0].Type);
            MethodInfo method;
            int methodOverload = 0;
            if (parameterExpressions.Length == 1)
            {
                method = isQueryable ? oneParamMethodQueryable : oneParamMethodEnumerable;
                methodOverload = isQueryable ? 1 : 2;
            }
            else if (parameterExpressions.Length == 2)
            {
                method = isQueryable ? twoParamMethodQueryable : twoParamMethodEnumerable;
                methodOverload = isQueryable ? 3 : 4;
            }
            else
                return null;

            return _specializedCache.GetOrAdd((parameterExpressions[0].Type.GenericTypeArguments.First(), methodName, methodOverload),
                method.MakeGenericMethod(parameterExpressions[0].Type.GenericTypeArguments));
        }


        private System.Reflection.MethodInfo? GetOrderMethodInfo(Expression[] parameterExpressions, MethodInfoValue.Types.MethodName methodName, MethodInfo oneParamMethodQueryable,
    MethodInfo oneParamMethodEnumerable, MethodInfo twoParamMethodQueryable, MethodInfo twoParamMethodEnumerable)
        {
            bool isQueryable = typeof(IQueryable).IsAssignableFrom(parameterExpressions[0].Type);
            MethodInfo method;
            int methodOverload = 0;
            if (parameterExpressions.Length == 1)
            {
                method = isQueryable ? oneParamMethodQueryable : oneParamMethodEnumerable;
                methodOverload = isQueryable ? 1 : 2;
            return _orderCache.GetOrAdd((parameterExpressions[0].Type.GenericTypeArguments.First(),null, methodName, methodOverload), method.MakeGenericMethod(parameterExpressions[0].Type.GenericTypeArguments));
            }
            else if (parameterExpressions.Length == 2)
            {
                return GetOrderPredicateMethodInfo(parameterExpressions, methodName,twoParamMethodQueryable, twoParamMethodEnumerable);
            }
            else
                return null;

        }

        private System.Reflection.MethodInfo? GetOrderPredicateMethodInfo(Expression[] parameterExpressions, MethodInfoValue.Types.MethodName methodName, MethodInfo methodQueryable, MethodInfo methodEnumerable)
        {
            bool isQueryable = typeof(IQueryable).IsAssignableFrom(parameterExpressions[0].Type);
            var method = isQueryable ? methodQueryable : methodEnumerable;
            var methodOverload = isQueryable ? 1 : 2;
            var types = isQueryable ? parameterExpressions[1].Type.GenericTypeArguments.Single().GenericTypeArguments : parameterExpressions[1].Type.GenericTypeArguments;
            return _orderCache.GetOrAdd((types[0], types[1], methodName, methodOverload), method.MakeGenericMethod(types));
        }


        private System.Reflection.MethodInfo? GetWhereMethodInfo(Expression[] parameterExpressions)
        {
            if (parameterExpressions.Length == 2)
            {
                MethodInfo method;
                bool isQueryable = typeof(IQueryable).IsAssignableFrom(parameterExpressions[0].Type);
                int methodOverload = 0;
                if (isQueryable)
                {
                    var funcArgsCount = parameterExpressions[1].Type.GenericTypeArguments.Single().GenericTypeArguments.Length;
                    method = funcArgsCount == 2 ? QueryableMethodInfos.Where : QueryableMethodInfos.WhereIndex;
                    methodOverload = (funcArgsCount == 2) ? 1 : 2;
                }
                else
                {
                    var funcArgsCount = parameterExpressions[1].Type.GenericTypeArguments.Length;
                    method = funcArgsCount == 2 ? EnumerableMethodInfos.Where : EnumerableMethodInfos.WhereIndex;
                    methodOverload = (funcArgsCount == 2) ? 3 : 4;
                }


                return _specializedCache.GetOrAdd((parameterExpressions[0].Type.GenericTypeArguments.First(), MethodInfoValue.Types.MethodName.Where, methodOverload),
                    method.MakeGenericMethod(parameterExpressions[0].Type.GenericTypeArguments));
            }
            return null;
        }

        private System.Reflection.MethodInfo? GetCustomMethod(string customName)
        {
            return _customCache.GetValueOrDefault(customName);
        }


    }
}
