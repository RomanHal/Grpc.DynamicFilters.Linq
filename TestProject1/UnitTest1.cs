using Grpc.DynamicFilters.Linq.Client;
using Grpc.DynamicFilters.Linq.Server;
using Grpc.DynamicFilters.Linq.Server.MethodsInfos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Testing.Platform.Extensions.Messages;
using System.Linq.Expressions;
using System.Reflection;

namespace TestProject1
{
    class TestObject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
        public InnerObject Inner { get; set; }
        public InnerListObject InnerList { get; set; }

    }

    class InnerObject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
    }

    class InnerListObject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
        public bool? BoolValue { get; set; }
        public InnerObject InnerObj { get; set; }
    }

    public class TestObj
    {
        public int Id { get; set; }
        public List<string> Strings { get; set; }
    }

    public class UnitTest1
    {
        TestObject Create(int id)
        {
            var testObj = new TestObject { Id = id, Name = $"Name{id}", Value = id == 0 ? 0 : id / 100 };
            testObj.Inner = CreateInner(id);
            testObj.InnerList = CreateInnerList(id);
            return testObj;
        }


        private InnerListObject CreateInnerList(int id)
        {
            throw new NotImplementedException();
        }

        private InnerObject CreateInner(int id)
        {
            throw new NotImplementedException();
        }

        [Fact]
        public void NodeToExpressionTest()
        {

            var root = new ExpressionNode
            {
                Comparison = new ComparisonNode
                {
                    Comparison = ComparisonNode.Types.ComparisonType.Greater,
                    LeftNode = new ExpressionNode
                    {
                        Property = new PropertyNode
                        {
                            InnerNode = new ExpressionNode { Param = new ParameterNode { TypeName = typeof(string).FullName, RefId = 1 } },
                            PropertyName = nameof(string.Length)
                        }
                    },
                    RightNode = new ExpressionNode
                    {
                        Value = new ValueNode { IntVal = 10 }
                    }
                }
            };

            var where = new ExpressionNode { Call = new CallNode { Method = new MethodInfoValue { Method = MethodInfoValue.Types.MethodName.Where } } };
            var lambda = new LambdaNode { Body = root };
            lambda.Parameters.Add(new ExpressionNode { Param = new ParameterNode { TypeName = typeof(string).FullName, RefId = 1 } });
            where.Call.Args.Add(new ExpressionNode { Property = new PropertyNode { InnerNode = new ExpressionNode { Param = new ParameterNode() { TypeName = typeof(TestObj).FullName } }, PropertyName = nameof(TestObj.Strings) } });
            where.Call.Args.Add(new ExpressionNode { Lambda = lambda });
            var first = new ExpressionNode { Call = new CallNode { Method = new MethodInfoValue { Method = MethodInfoValue.Types.MethodName.First } } };
            first.Call.Args.Add(where);
            var converter = new NodeExpressionConverter<List<object>>(new MethodInfoValueToMethodInfoConverter());
            var expression = converter.Convert(root);
            var expressionCall = converter.Convert(where);
            var expressionFirst = converter.Convert(first);
        }

        [Fact]
        public void ExpressionToNode()
        {
            var list = new List<TestObj>().AsQueryable().Where(c => c.Strings.Count() > 12);
            var node = new ExpressionTreeVisitor<TestObj>().Translate(list.Expression);
        }


        [Fact]
        public void ExpressionToNodeWithSource()
        {
            var list = new List<TestObj>().AsQueryable().Where(c => c.Strings.Count() > 12);
            var visitor = new ExpressionTreeVisitor<TestObj>().Translate(list.Expression);
            var converter = new NodeExpressionConverter<List<TestObj>>(new MethodInfoValueToMethodInfoConverter());
            var expression = converter.ConverAppend(new List<TestObj>().AsQueryable().Expression, visitor);
        }

        private static TestDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<TestDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new TestDbContext(options);
        }
        [Fact]
        public void FullTest1()
        {
            var dbContext = CreateDbContext();
            var set = dbContext.Set<TestObj>();
            var list = new List<TestObj>().AsQueryable().Where(c => c.Strings.Where(c=>c.Length >2).Any());
            var visitor = new ExpressionTreeVisitor<TestObj>().Translate(list.Expression);
            var converter = new NodeExpressionConverter<List<TestObj>>(new MethodInfoValueToMethodInfoConverter());
            var expression = converter.ConverAppend(set.AsQueryable().Expression, visitor);
            var exp = set.AsQueryable().Expression;
            var queryable = set.AsQueryable().Provider.CreateQuery<TestObj>(expression);

        }

        class TestSource : IAsyncQuerySource<TestObj>
        {
            private readonly NodeExpressionConverter<List<TestObj>> converter;
            private readonly IQueryable<TestObj> source;

            public TestSource(NodeExpressionConverter<List<TestObj>> converter, IQueryable<TestObj> source)
            {
                this.converter = converter;
                this.source = source;
            }

            public Task<V> GetScalarAsync<V>(ExpressionNode node)
            {
                var expression = converter.ConverAppend(source.Expression, node);
                if (source.Provider is IAsyncQueryProvider asycProvider)
                {
                    return asycProvider.ExecuteAsync<Task<V>>(expression);
                }
                throw new NotImplementedException();
            }

            public V GetScalarBlocking<V>(ExpressionNode node)
            {
                var expression = converter.ConverAppend(source.Expression, node);
                return source.Provider.Execute<V>(expression);
            }

            public IAsyncEnumerable<TestObj> GetValuesAsync(ExpressionNode node)
            {
                var expression = converter.ConverAppend(source.Expression, node);
                if (source.Provider is IAsyncQueryProvider asycProvider)
                {
                    return asycProvider.ExecuteAsync<IAsyncEnumerable<TestObj>>(expression);
                }
                throw new NotImplementedException();
            }

            public IEnumerable<TestObj> GetValuesBlocking(ExpressionNode node)
            {
                var expression = converter.ConverAppend(source.Expression, node);
                return source.Provider.Execute<IEnumerable<TestObj>>(expression);
                throw new NotImplementedException();
            }
        }

        [Fact]
        public void FullTestWIthExecution()
        {
            var dbContext = CreateDbContext();
            var set = dbContext.Set<TestObj>();
            set.Add(new TestObj() { Id = 123, Strings = new List<string> { "It", "Works" } });
            set.Add(new TestObj() { Id = 1, Strings = new List<string> { "It", "Works" } });
            dbContext.SaveChanges();
            var queryProvider = new GrpcQueryProvider<TestObj>(new TestSource(new NodeExpressionConverter<List<TestObj>>(new MethodInfoValueToMethodInfoConverter()), set));
            var grpcSet = new GrpcSet<TestObj>(queryProvider);
            var query = grpcSet.Where(x => x.Id > 44);
            var result = query.Count();
            var result2 = query.OrderByDescending(c => c.Id).First();


            var list = new List<TestObj>().AsQueryable().Where(c => c.Strings.OrderBy(c => c).Count() > 12);
            var visitor = new ExpressionTreeVisitor<TestObj>().Translate(list.Expression);
            var converter = new NodeExpressionConverter<List<TestObj>>(new MethodInfoValueToMethodInfoConverter());
            var expression = converter.ConverAppend(set.AsQueryable().Expression, visitor);
            var exp = set.AsQueryable().Expression;
            var queryable = set.AsQueryable().Provider.CreateQuery<TestObj>(expression);

        }

        [Fact]
        public void AddSupported()
        {
                var list = new List<TestObj>().AsQueryable().Where(c => c.Strings.Any(a => a == "bbb" + "x"));
                var visitor = new ExpressionTreeVisitor<TestObj>().Translate(list.Expression);
        }

        [Fact]
        public void ExternalParameterNotSupported()
        {
            Assert.Throws<NotSupportedException>(() =>
            {
                var x = "aaa";
                var list = new List<TestObj>().AsQueryable().Where(c => c.Strings.Any(a => a == "bbb" + x));
                var visitor = new ExpressionTreeVisitor<TestObj>().Translate(list.Expression);
            });
        }



        [Fact]
        public void StringFormatNotSupported()
        {
            Assert.Throws<NotSupportedException>(() =>
            {
                var x = "aaa";
                var list = new List<TestObj>().AsQueryable().Where(c => c.Strings.Any(a => a == $"bbb{x}"));
                var visitor = new ExpressionTreeVisitor<TestObj>().Translate(list.Expression);
            });
        }

        [Fact]
        public void ArrayArgNotSupported()
        {
            Assert.Throws<NotSupportedException>(() =>
            {
                string[] x = ["aaa", "bbb", "ccc"];
                var list = new List<TestObj>().AsQueryable().Where(c => c.Strings.Any(a => x.Any(z => z == a)));
                var visitor = new ExpressionTreeVisitor<TestObj>().Translate(list.Expression);
            });
        }
    }
}
