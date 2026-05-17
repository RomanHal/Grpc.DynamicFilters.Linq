using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.DynamicFilters.Linq.Server;
using GrpcService1;
using GrpcTestContract;
using GrpcTestService;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace GrpcTestService.Services
{
    public class GreeterService : Greeter.GreeterBase
    {
        private readonly TestDbContext dbContext;
        private readonly NodeExpressionConverter<Hello> nodeExpressionConverter;

        public GreeterService(TestDbContext dbContext, NodeExpressionConverter<Hello> nodeExpressionConverter)
        {
            this.dbContext = dbContext;
            this.nodeExpressionConverter = nodeExpressionConverter;
        }

        public override Task<HelloReply> SayHello2(ExpressionNode request, ServerCallContext context)
        {
            var expression = nodeExpressionConverter.ConverAppend(dbContext.HelloSet.AsQueryable().Expression,request);
            var result = dbContext.HelloSet.AsQueryable().Provider.Execute<IEnumerable<Hello>>(expression);
            var replyObject = new HelloReply();
            replyObject.Hellos.AddRange(result);

            return Task.FromResult(replyObject);
        }

        public override Task<ScalarResponse> ScalarSayHello2(ExpressionNode request, ServerCallContext context)
        {
            var expression = nodeExpressionConverter.ConverAppend(dbContext.HelloSet.AsQueryable().Expression, request);
            var result = dbContext.HelloSet.AsQueryable().Provider.Execute(expression);
            var replyObject = new ScalarResponse();

            var type = result.GetType();
            if (type == typeof(string))
                replyObject.StringVal = (string)result;
            if (type == typeof(int))
                replyObject.IntVal = (int)result;
            if (type == typeof(long))
                replyObject.LongVal = (long)result;
            if (type == typeof(float))
                replyObject.FloatVal = (float)result;
            if (type == typeof(double))
                replyObject.DoubleVal = (double)result;
            if (type == typeof(decimal))
                replyObject.DecimalVal = ((decimal)result).ToString();
            
            return Task.FromResult(replyObject);
        }

        
    }
}
