using Google.Protobuf.WellKnownTypes;
using Grpc.DynamicFilters.Linq.Server.MethodsInfos;
using Grpc.Net.Client.Configuration;
using System.Collections;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using System.Xml.Linq;

namespace Grpc.DynamicFilters.Linq.Server
{

    //has state must be scoped/ transient in concurency
    public class NodeExpressionConverter<T>
    {
        private readonly MethodInfoValueToMethodInfoConverter valueToMethodInfoConverter;

        public NodeExpressionConverter(MethodInfoValueToMethodInfoConverter valueToMethodInfoConverter)
        {
            this.valueToMethodInfoConverter = valueToMethodInfoConverter;
        }

        Dictionary<int, ParameterExpression> _parametersDict = [];
        Expression _source;

        public Expression ConverAppend(Expression source, ExpressionNode criteria)
        {
            _source = source;
            return Convert(criteria);
        }


        public Expression Convert(ExpressionNode node)
        {
            switch (node.NodeValueCase)
            {
                case ExpressionNode.NodeValueOneofCase.None:
                    throw new NotImplementedException();
                case ExpressionNode.NodeValueOneofCase.Root:
                    return GetRootExpression();
                case ExpressionNode.NodeValueOneofCase.Value:
                    return ConvertToConstExpression(node.Value);
                case ExpressionNode.NodeValueOneofCase.Logical:
                    return ConvertToLogicalExpression(node.Logical);
                case ExpressionNode.NodeValueOneofCase.Comparison:
                    return ConvertToComparisonExpression(node.Comparison);
                case ExpressionNode.NodeValueOneofCase.Arithmetical:
                    return ConvertToArithmeticalExpression(node.Arithmetical);
                case ExpressionNode.NodeValueOneofCase.Call:
                    return ConvertToCallExpression(node.Call);
                case ExpressionNode.NodeValueOneofCase.Lambda:
                    return ConvertToLambdaExpression(node.Lambda);
                case ExpressionNode.NodeValueOneofCase.Property:
                    return ConvertToPropertExpression(node.Property);
                case ExpressionNode.NodeValueOneofCase.Param:
                    return ConvertToParamExpression(node.Param);
                case ExpressionNode.NodeValueOneofCase.Unary:
                    return ConvertToUnaryExpression(node.Unary);
                default: throw new NotSupportedException($"Value {node.NodeValueCase} of {nameof(ExpressionNode.NodeValueOneofCase)} is not supported");
            }


        }

        private Expression ConvertToUnaryExpression(UnaryNode unary)
        {

            switch ( unary.NodeType)
            {
                case UnaryNode.Types.UnaryType.Negate:
                    return Expression.Negate(Convert(unary.Body));
                case UnaryNode.Types.UnaryType.Quote:
                    return Expression.Quote(Convert(unary.Body));

                default: throw new NotSupportedException($"Value {unary.NodeType} of {nameof(UnaryNode.Types.UnaryType)} is not supported");
            }
        }

        private Expression ConvertToArithmeticalExpression(ArithmeticalNode comparison)
        {
            {
                var leftExpression = Convert(comparison.LeftNode);
                var rightExpression = Convert(comparison.RightNode);

                return comparison.Operator switch
                {
                    ArithmeticalNode.Types.ArtmethicalOperator.Add => Expression.GreaterThan(leftExpression, rightExpression),
                    ArithmeticalNode.Types.ArtmethicalOperator.Substract => Expression.GreaterThanOrEqual(leftExpression, rightExpression),
                    ArithmeticalNode.Types.ArtmethicalOperator.Divide => Expression.LessThan(leftExpression, rightExpression),
                    ArithmeticalNode.Types.ArtmethicalOperator.Multiply => Expression.LessThanOrEqual(leftExpression, rightExpression),
                    ArithmeticalNode.Types.ArtmethicalOperator.Modulo => Expression.LessThanOrEqual(leftExpression, rightExpression),
                    _ => throw new NotSupportedException($"Value {comparison.Operator} of {nameof(ArithmeticalNode.Types.ArtmethicalOperator)} is not supported"),
                };
            }
        }
        private Expression GetRootExpression()
        {
            if (_source == null)
                return Expression.Constant(new List<T>().AsQueryable());
            return _source;
        }

        private Expression ConvertToParamExpression(ParameterNode param)
        {
            if (_parametersDict.TryGetValue(param.RefId, out var result))
            {
                return result;
            }
            var typename = param.TypeName;
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(typename)).FirstOrDefault(t => t != null);//Add cache
            if (type == null)
                throw new ArgumentException($"Cannot load type from name {typename}");
            var paramExpression = Expression.Parameter(type);
            _parametersDict.Add(param.RefId, paramExpression);
            return paramExpression;
        }

        ConcurrentDictionary<(System.Type type, string propertyName), PropertyInfo> _propertyCache = new();
        private Expression ConvertToPropertExpression(PropertyNode property)
        {
            var innerExpression = Convert(property.InnerNode);

            var type = innerExpression.Type;
            var propertyInfo = _propertyCache.GetOrAdd((type, property.PropertyName), x => x.type.GetProperty(x.propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                ?? throw new ArgumentException($"Type {x.type} don't have property named {x.propertyName}"));

            return Expression.Property(innerExpression, propertyInfo);
        }

        private Expression ConvertToLambdaExpression(LambdaNode lambda)
        {
            ParameterExpression[] parameterExpressions = lambda.Parameters.AsEnumerable().Select(c => Convert(c) as ParameterExpression).Where(c => c != null).Cast<ParameterExpression>().ToArray();
            var bodyExpression = Convert(lambda.Body);
            return Expression.Lambda(bodyExpression, parameterExpressions);
        }

        private Expression ConvertToCallExpression(CallNode call)
        {
            var instanceExpression = call.Instance == null || call.Instance.NodeValueCase == ExpressionNode.NodeValueOneofCase.None ? null : Convert(call.Instance);
            Expression[] test = call.Args.AsEnumerable().Select(c => Convert(c)).Where(c => c != null).ToArray();
            ParameterExpression[] parameterExpressions = call.Args.AsEnumerable().Select(c => Convert(c) as ParameterExpression).Where(c => c != null).Cast<ParameterExpression>().ToArray();
            var methodInfo = GetMethodInfo(call.Method, instanceExpression, test);

            return Expression.Call(instanceExpression, methodInfo, test);
        }


        System.Reflection.MethodInfo GetMethodInfo(MethodInfoValue methodInfo, Expression? instanceExpression, Expression[] parameterExpressions)
        {
            return valueToMethodInfoConverter.GetMethodInfo(methodInfo, instanceExpression, parameterExpressions);
        }


        private Expression ConvertToComparisonExpression(ComparisonNode comparison)
        {
            var leftExpression = Convert(comparison.LeftNode);
            var rightExpression = Convert(comparison.RightNode);

            return comparison.Comparison switch
            {
                ComparisonNode.Types.ComparisonType.Greater => Expression.GreaterThan(leftExpression, rightExpression),
                ComparisonNode.Types.ComparisonType.GreaterOrEqual => Expression.GreaterThanOrEqual(leftExpression, rightExpression),
                ComparisonNode.Types.ComparisonType.Less => Expression.LessThan(leftExpression, rightExpression),
                ComparisonNode.Types.ComparisonType.LessOrEqual => Expression.LessThanOrEqual(leftExpression, rightExpression),
                ComparisonNode.Types.ComparisonType.Equal => Expression.Equal(leftExpression, rightExpression),
                ComparisonNode.Types.ComparisonType.NotEqual => Expression.NotEqual(leftExpression, rightExpression),
                _ => throw new NotSupportedException($"Value {comparison.Comparison} of {nameof(ComparisonNode.Types.ComparisonType)} is not supported"),
            };

        }

        private Expression ConvertToLogicalExpression(LogicalNode logical)
        {
            var leftExpression = Convert(logical.LeftNode);
            var rightExpression = Convert(logical.RightNode);

            return logical.Operator switch
            {
                LogicalNode.Types.LogicalOperator.And => Expression.AndAlso(leftExpression, Convert(logical.LeftNode)),
                LogicalNode.Types.LogicalOperator.Or => Expression.OrElse(leftExpression, Convert(logical.LeftNode)),
                LogicalNode.Types.LogicalOperator.Xor => Expression.ExclusiveOr(leftExpression, Convert(logical.LeftNode)),
                _ => throw new NotSupportedException($"Value {logical.Operator} of {nameof(LogicalNode.Types.LogicalOperator)} is not supported`")
            };

        }

        private Expression ConvertToConstExpression(ValueNode value)
        {
            return value.KindCase switch
            {
                ValueNode.KindOneofCase.StringVal => Expression.Constant(value.StringVal, typeof(string)),
                ValueNode.KindOneofCase.BoolVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(bool?)) : Expression.Constant(value.BoolVal, typeof(bool?)) : Expression.Constant(value.BoolVal, typeof(bool)),
                ValueNode.KindOneofCase.IntVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(int?)) : Expression.Constant(value.IntVal, typeof(int?)) : Expression.Constant(value.IntVal, typeof(int)),
                ValueNode.KindOneofCase.LongVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(long?)) : Expression.Constant(value.LongVal, typeof(long?)) : Expression.Constant(value.LongVal, typeof(long)),
                ValueNode.KindOneofCase.FloatVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(float?)) : Expression.Constant(value.FloatVal, typeof(float?)) : Expression.Constant(value.FloatVal, typeof(float)),
                ValueNode.KindOneofCase.DoubleVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(double?)) : Expression.Constant(value.DoubleVal, typeof(double?)) : Expression.Constant(value.DoubleVal, typeof(double)),
                ValueNode.KindOneofCase.DecimalVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(decimal?)) : Expression.Constant(System.Convert.ToDecimal(value.DecimalVal) as decimal?, typeof(decimal?))
                                                    : Expression.Constant(System.Convert.ToDecimal(value.DecimalVal), typeof(decimal)),
                ValueNode.KindOneofCase.BytesVal => Expression.Constant(value.DoubleVal, typeof(byte[])),
                ValueNode.KindOneofCase.GuidVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(Guid?)) : Expression.Constant(Guid.Parse(value.GuidVal), typeof(Guid?)) : Expression.Constant(Guid.Parse(value.GuidVal), typeof(Guid)),
                ValueNode.KindOneofCase.DatetimeVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(DateTimeOffset?)) : Expression.Constant(value.DatetimeVal.ToDateTimeOffset(), typeof(DateTimeOffset?))
                                                    : Expression.Constant(value.DatetimeVal.ToDateTimeOffset(), typeof(DateTimeOffset)),
                ValueNode.KindOneofCase.TimespanVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(TimeSpan?)) : Expression.Constant(value.TimespanVal.ToTimeSpan(), typeof(TimeSpan?))
                                                    : Expression.Constant(value.TimespanVal.ToTimeSpan(), typeof(TimeSpan)),
                ValueNode.KindOneofCase.EnumVal => value.Nullable ? value.NullVal ? Expression.Constant(null, typeof(int?)) : Expression.Constant(value.EnumVal, typeof(int?)) : Expression.Constant(value.EnumVal, typeof(int)),
                _ => throw new NotSupportedException($"Value {value.KindCase} of {nameof(ValueNode.KindOneofCase)} is not supported`")
            };
        }
    }
}
