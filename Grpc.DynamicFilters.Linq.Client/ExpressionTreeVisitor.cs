using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using System.Collections;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Xml.Linq;

namespace Grpc.DynamicFilters.Linq.Client
{

    public interface IExpressionToGrpcTreeTranslator<T>
    {
        ExpressionNode Translate(Expression expression);
    }

    public class ExpressionTreeVisitor<T> : ExpressionVisitor, IExpressionToGrpcTreeTranslator<T>
    {

        public Stack<ExpressionNode> Translated { get; set; } = new Stack<ExpressionNode>();

        Dictionary<ParameterExpression, ParameterNode> _paramDictionary = new();
        protected override Expression VisitLambda<D>(Expression<D> node)
        {
            var wrappingNode = new ExpressionNode();
            var lambdaNode = new LambdaNode();
            Visit(node.Body);
            lambdaNode.Body = Translated.Pop();

            foreach (var param in node.Parameters)
            {
                Visit(param);
                lambdaNode.Parameters.Add(Translated.Pop());
            }
            wrappingNode.Lambda = lambdaNode;
            Translated.Push(wrappingNode);
            return node;
        }

        protected override Expression VisitUnary(UnaryExpression node)
        {
            switch (node.NodeType)
            {
                case ExpressionType.Negate:
                case ExpressionType.NegateChecked:
                    var negateNode = new UnaryNode() { NodeType = UnaryNode.Types.UnaryType.Negate };
                    Visit(node.Operand);
                    negateNode.Body = Translated.Pop();
                    Translated.Push(new ExpressionNode { Unary = negateNode });
                    break;
                case ExpressionType.Quote:
                    var quoteNode = new UnaryNode() { NodeType = UnaryNode.Types.UnaryType.Quote };
                    Visit(node.Operand);
                    quoteNode.Body = Translated.Pop();
                    Translated.Push(new ExpressionNode { Unary = quoteNode });
                    break;
                default: throw new NotSupportedException($"{node.NodeType} is not supported.");
            }

            return node;
        }


        protected override Expression VisitBinary(BinaryExpression node)
        {
            switch (node.NodeType)
            {
                case ExpressionType.AndAlso:
                case ExpressionType.And:
                case ExpressionType.OrElse:
                case ExpressionType.Or:
                case ExpressionType.ExclusiveOr:
                    HandleLogicalBinary(node);
                    break;

                case ExpressionType.GreaterThan:
                case ExpressionType.GreaterThanOrEqual:
                case ExpressionType.LessThan:
                case ExpressionType.LessThanOrEqual:
                case ExpressionType.Equal:
                case ExpressionType.NotEqual:
                    HandleComparisonBinary(node);
                    break;

                case ExpressionType.Add:
                case ExpressionType.AddChecked:
                case ExpressionType.Subtract:
                case ExpressionType.SubtractChecked:
                case ExpressionType.Multiply:
                case ExpressionType.MultiplyChecked:
                case ExpressionType.Divide:
                case ExpressionType.Modulo:
                    HandleArithmeticalBinary(node);
                    break;
                default: throw new NotSupportedException($"{node.NodeType} is not supported.");
            }



            return node;
        }

        private void HandleArithmeticalBinary(BinaryExpression node)
        {
            var wrappingNode = new ExpressionNode();
            var comparisonNode = new ArithmeticalNode();

            (comparisonNode.LeftNode, comparisonNode.RightNode) = SetLeftAndRightNodes(node);

            comparisonNode.Operator = node.NodeType switch
            {
                ExpressionType.Add => ArithmeticalNode.Types.ArtmethicalOperator.Add,
                ExpressionType.AddChecked => ArithmeticalNode.Types.ArtmethicalOperator.Add,
                ExpressionType.Subtract => ArithmeticalNode.Types.ArtmethicalOperator.Substract,
                ExpressionType.SubtractChecked => ArithmeticalNode.Types.ArtmethicalOperator.Substract,
                ExpressionType.Multiply => ArithmeticalNode.Types.ArtmethicalOperator.Multiply,
                ExpressionType.MultiplyChecked => ArithmeticalNode.Types.ArtmethicalOperator.Multiply,
                ExpressionType.Divide => ArithmeticalNode.Types.ArtmethicalOperator.Divide,
                ExpressionType.Modulo => ArithmeticalNode.Types.ArtmethicalOperator.Modulo,
                _ => throw new NotSupportedException($"{nameof(ComparisonNode)} does not support {node.NodeType}.")
            };
            wrappingNode.Arithmetical = comparisonNode;
            Translated.Push(wrappingNode);
        }

        private void HandleComparisonBinary(BinaryExpression node)
        {
            var wrappingNode = new ExpressionNode();
            var comparisonNode = new ComparisonNode();

            (comparisonNode.LeftNode, comparisonNode.RightNode) = SetLeftAndRightNodes(node);

            comparisonNode.Comparison = node.NodeType switch
            {
                ExpressionType.GreaterThan => ComparisonNode.Types.ComparisonType.Greater,
                ExpressionType.GreaterThanOrEqual => ComparisonNode.Types.ComparisonType.GreaterOrEqual,
                ExpressionType.LessThan => ComparisonNode.Types.ComparisonType.Less,
                ExpressionType.LessThanOrEqual => ComparisonNode.Types.ComparisonType.LessOrEqual,
                ExpressionType.Equal => ComparisonNode.Types.ComparisonType.Equal,
                ExpressionType.NotEqual => ComparisonNode.Types.ComparisonType.NotEqual,
                _ => throw new NotSupportedException($"{nameof(ComparisonNode)} does not support {node.NodeType}.")
            };
            wrappingNode.Comparison = comparisonNode;
            Translated.Push(wrappingNode);
        }

        private void HandleLogicalBinary(BinaryExpression node)
        {
            var wrappingNode = new ExpressionNode();
            var comparisonNode = new LogicalNode();

            (comparisonNode.LeftNode, comparisonNode.RightNode) = SetLeftAndRightNodes(node);

            comparisonNode.Operator = node.NodeType switch
            {
                ExpressionType.And => LogicalNode.Types.LogicalOperator.And,
                ExpressionType.AndAlso => LogicalNode.Types.LogicalOperator.And,
                ExpressionType.Or => LogicalNode.Types.LogicalOperator.Or,
                ExpressionType.OrElse => LogicalNode.Types.LogicalOperator.Or,
                ExpressionType.ExclusiveOr => LogicalNode.Types.LogicalOperator.Xor,
                _ => throw new NotSupportedException($"{nameof(ComparisonNode)} does not support {node.NodeType}.")
            };
            wrappingNode.Logical = comparisonNode;
            Translated.Push(wrappingNode);
        }

        private (ExpressionNode left, ExpressionNode right) SetLeftAndRightNodes(BinaryExpression node)
        {
            Visit(node.Right);
            var translatedRight = Translated.Pop();

            Visit(node.Left);

            var translatedLeft = Translated.Pop();

            return (translatedLeft, translatedRight);
        }

        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            var wrappingNode = new ExpressionNode();
            var callingNode = new CallNode();
            var method = node.Method;
            callingNode.Method = ToMethodInfoValue(method);
            var instance = node.Object;
            if (instance == null)
            {
                callingNode.Instance = null;
            }
            else
            {
                Visit(instance);
                var callingInstance = Translated.Pop();
                callingNode.Instance = callingInstance;
            }

            if (node.Arguments != null)
                foreach (var argument in node.Arguments)
                {
                    Visit(argument);
                    var valueToAdd = Translated.Pop();
                    callingNode.Args.Add(valueToAdd);
                }

            wrappingNode.Call = callingNode;
            Translated.Push(wrappingNode);

            return node;
        }

        MethodInfoValue ToMethodInfoValue(MethodInfo method)
        {
            var isEnumerableOrQueryableDeclaringType = method.DeclaringType == typeof(Enumerable) || method.DeclaringType == typeof(Queryable);
            if (method.Name == nameof(Enumerable.Where) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Where };
            if (method.Name == nameof(Enumerable.First) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.First };
            if (method.Name == nameof(Enumerable.FirstOrDefault) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.FirstOrDefault };
            if (method.Name == nameof(Enumerable.Single) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Single };
            if (method.Name == nameof(Enumerable.SingleOrDefault) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.SingleOrDefault };
            if (method.Name == nameof(Enumerable.All) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.All };
            if (method.Name == nameof(Enumerable.Any) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Any };
            if (method.Name == nameof(string.ToUpper) && method.DeclaringType == typeof(string))
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.ToUpper };
            if (method.Name == nameof(string.ToLower) && method.DeclaringType == typeof(string))
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.ToLower };
            if (method.Name == nameof(string.StartsWith) && method.DeclaringType == typeof(string))
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.StartsWith };
            if (method.Name == nameof(string.Contains) && method.DeclaringType == typeof(string))
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Contains };
            if (method.Name == nameof(string.EndsWith) && method.DeclaringType == typeof(string))
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.EndsWith };
            if (method.Name == nameof(string.IsNullOrEmpty) && method.DeclaringType == typeof(string))
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.IsNullOrEmpty };
            if (method.Name == nameof(Enumerable.Skip) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Skip };
            if (method.Name == nameof(Enumerable.Take) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Take };
            if (method.Name == nameof(Enumerable.Count) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Count };
            if (method.Name == nameof(Enumerable.Order) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Order };
            if (method.Name == nameof(Enumerable.OrderBy) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.Order };
            if (method.Name == nameof(Enumerable.OrderDescending) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.OrderDesc };
            if (method.Name == nameof(Enumerable.OrderByDescending) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.OrderDesc };
            if (method.Name == nameof(Enumerable.ThenBy) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.OrderThen };
            if (method.Name == nameof(Enumerable.ThenByDescending) && isEnumerableOrQueryableDeclaringType)
                return new MethodInfoValue() { Method = MethodInfoValue.Types.MethodName.OrderDescThen };

            return TranslateToDefinedCustomMethod(method) ?? throw new NotSupportedException($"Method {method.Name} of type {method.DeclaringType} is not supported.");
        }

        private MethodInfoValue? TranslateToDefinedCustomMethod(MethodInfo method)
        {
            return null;
        }

        protected override Expression VisitMember(MemberExpression node)
        {
            var wrappingNode = new ExpressionNode();
            var propertyNode = new PropertyNode();

            Visit(node.Expression);
            var innerNode = Translated.Pop();
            propertyNode.InnerNode = innerNode;
            propertyNode.PropertyName = node.Member.Name;


            wrappingNode.Property = propertyNode;
            Translated.Push(wrappingNode);

            return node;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            var wrappingNode = new ExpressionNode();
            if (_paramDictionary.TryGetValue(node, out var param))
            {
                wrappingNode.Param = param;
                Translated.Push(wrappingNode);
                return node;
            }
            var parameterNode = new ParameterNode();

            parameterNode.TypeName = node.Type.FullName;
            parameterNode.RefId = _paramDictionary.Count + 1;

            _paramDictionary.Add(node, parameterNode);
            wrappingNode.Param = parameterNode;
            Translated.Push(wrappingNode);

            return node;
        }

        protected override Expression VisitConstant(ConstantExpression node)
        {
            var wrappingNode = new ExpressionNode();

            if ((node.Type).IsAssignableTo(typeof(IEnumerable<T>)))
            {

                Translated.Push(new ExpressionNode { Root = true });
                return node;
            }

            var valueNode = TranslateToValueNode(node.Type, node.Value);
            if (valueNode == null && node.Type.IsAssignableTo(typeof(IEnumerable)))
                valueNode = new ValueNode { Values = TransformToNodeList(node) };

            if (valueNode == null)
                throw new NotSupportedException($"{node.Value!.GetType()} is not supported");
            wrappingNode.Value = valueNode;
            Translated.Push(wrappingNode);
            return node;
        }

        ValueNode? TranslateToValueNode(System.Type type, object? value)
        {
            var valueNode = new ValueNode { };
            valueNode.NullVal = value == null;
            valueNode.Nullable = Nullable.GetUnderlyingType(type) != null;
            switch (type)
            {
                case System.Type t when t == typeof(object) && valueNode.NullVal:
                    break;
                case System.Type t when t == typeof(string):
                    valueNode.StringVal = valueNode.NullVal ? string.Empty : (string?)value;
                    break;
                case System.Type t when t == typeof(bool):
                    valueNode.BoolVal = (bool)value!;
                    break;
                case System.Type t when t == typeof(bool?):
                    valueNode.BoolVal = valueNode.NullVal ? default : (bool)value!;
                    break;
                case System.Type t when t == typeof(int):
                    valueNode.IntVal = (int)value!;
                    break;
                case System.Type t when t == typeof(int?):
                    valueNode.IntVal = valueNode.NullVal ? default : (int)value!;
                    break;
                case System.Type t when t == typeof(long):
                    valueNode.LongVal = (long)value!;
                    break;
                case System.Type t when t == typeof(long?):
                    valueNode.LongVal = valueNode.NullVal ? default : (long)value!;
                    break;
                case System.Type t when t == typeof(float):
                    valueNode.FloatVal = (float)value!;
                    break;
                case System.Type t when t == typeof(float?):
                    valueNode.FloatVal = valueNode.NullVal ? default : (float)value!;
                    break;
                case System.Type t when t == typeof(double):
                    valueNode.DoubleVal = (double)value!;
                    break;
                case System.Type t when t == typeof(double?):
                    valueNode.DoubleVal = valueNode.NullVal ? default : (double)value!;
                    break;
                case System.Type t when t == typeof(TimeSpan):
                    valueNode.TimespanVal = Duration.FromTimeSpan((TimeSpan)value!);
                    break;
                case System.Type t when t == typeof(TimeSpan?):
                    valueNode.TimespanVal = valueNode.NullVal ? default : Duration.FromTimeSpan((TimeSpan)value!);
                    break;
                case System.Type t when t == typeof(DateTime):
                    valueNode.DatetimeVal = Timestamp.FromDateTime(((DateTime)value!).ToUniversalTime());
                    break;
                case System.Type t when t == typeof(DateTime?):
                    valueNode.DatetimeVal = valueNode.NullVal ? default : Timestamp.FromDateTime(((DateTime)value!).ToUniversalTime());
                    break;
                case System.Type t when t == typeof(DateTimeOffset):
                    valueNode.DatetimeVal = Timestamp.FromDateTimeOffset(((DateTimeOffset)value!).ToUniversalTime());
                    break;
                case System.Type t when t == typeof(DateTimeOffset?):
                    valueNode.DatetimeVal = valueNode.NullVal ? default : Timestamp.FromDateTimeOffset(((DateTimeOffset)value!).ToUniversalTime());
                    break;
                case System.Type t when t == typeof(decimal):
                    valueNode.DecimalVal = ((decimal)value!).ToString(CultureInfo.InvariantCulture);
                    break;
                case System.Type t when t == typeof(decimal?):
                    valueNode.DecimalVal = valueNode.NullVal ? default : ((decimal)value!).ToString(CultureInfo.InvariantCulture);
                    break;
                case System.Type t when t == typeof(Guid):
                    valueNode.GuidVal = ((Guid)value!).ToString();
                    break;
                case System.Type t when t == typeof(Guid?):
                    valueNode.GuidVal = valueNode.NullVal ? default : ((Guid)value!).ToString();
                    break;
                case System.Type t when t == typeof(byte[]):
                    valueNode.BytesVal = valueNode.NullVal ? UnsafeByteOperations.UnsafeWrap((byte[])[]) : UnsafeByteOperations.UnsafeWrap((byte[])value!);
                    break;
                case System.Type t when t.IsEnum:
                    valueNode.EnumVal = (int)value!;
                    break;
                case System.Type t when t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>) && t.GenericTypeArguments.Single().IsEnum:
                    valueNode.Nullable = true;
                    valueNode.NullVal = value == null;
                    valueNode.EnumVal = valueNode.NullVal ? default : ((int)value!);
                    break;

                default: return null;
            }
            return valueNode;
        }



        private ListValue TransformToNodeList(ConstantExpression valueExpression)
        {
            var outerType = valueExpression.Type;
            var innerType = outerType.IsGenericType ? outerType.GenericTypeArguments.Single() : throw new ArgumentException($"Non generic {nameof(IEnumerable)} is not supported");

            var list = new ListValue();
            if (valueExpression.Value == null)
            {
                var mockNodeValue = TranslateToValueNode(innerType, null);
                if (mockNodeValue == null)
                    throw new NotSupportedException($"{valueExpression.Value!.GetType()} is not supported");
                list.IsNull = true;
                list.Values.Add(mockNodeValue);
                return list;
            }

            var ienumerableValue = valueExpression.Value as IEnumerable;
            foreach (var value in ienumerableValue!)
            {
                list.Values.Add(TranslateToValueNode(innerType, value));
            }
            return list;
        }

        void Reset()
        {
            Translated.Clear();
            _paramDictionary.Clear();
        }

        public ExpressionNode Translate(Expression expression)
        {
            Reset();
            Visit(expression);
            var translatedNode = Translated.Pop();
            return translatedNode;
        }
    }
}
