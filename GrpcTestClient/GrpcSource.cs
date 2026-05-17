using Google.Protobuf.WellKnownTypes;
using Grpc.DynamicFilters.Linq.Client;
using GrpcTestContract;
using System;
using System.Collections.Generic;
using System.Text;

namespace GrpcTestClient
{
    internal class GrpcSource : IAsyncQuerySource<Hello>
    {
        private readonly Greeter.GreeterClient greeterClient;

        public GrpcSource(Greeter.GreeterClient greeterClient)
        {
            this.greeterClient = greeterClient;
        }

        public async Task<V> GetScalarAsync<V>(ExpressionNode node)
        {
            var result = greeterClient.ScalarSayHello2Async(node);
            var value = await result.ResponseAsync;
            return HandleScalar<V>(value);
        }


        public V GetScalarBlocking<V>(ExpressionNode node)
        {
            var result = greeterClient.ScalarSayHello2(node);
            return HandleScalar<V>(result);
        }

        public async IAsyncEnumerable<Hello> GetValuesAsync(ExpressionNode node)
        {
            var result = greeterClient.SayHello2Async(node);
            var resultMessage = await result.ResponseAsync;
            foreach (var value in resultMessage.Hellos) 
            {
                yield return value;
            }
        }

        public IEnumerable<Hello> GetValuesBlocking(ExpressionNode node)
        {
            var resultMessage = greeterClient.SayHello2(node);
            foreach (var value in resultMessage.Hellos)
            {
                yield return value;
            }
        }
        private static V HandleScalar<V>(ScalarResponse value)
        {
            object? mappedValue = value.KindCase switch
            {
                ScalarResponse.KindOneofCase.StringVal => value.StringVal,
                ScalarResponse.KindOneofCase.BoolVal => value.BoolVal,
                ScalarResponse.KindOneofCase.IntVal => value.IntVal,
                ScalarResponse.KindOneofCase.LongVal => value.LongVal,
                ScalarResponse.KindOneofCase.FloatVal => value.FloatVal,
                ScalarResponse.KindOneofCase.DoubleVal => value.DoubleVal,
                ScalarResponse.KindOneofCase.DecimalVal => value.DecimalVal,
                _ => throw new NotSupportedException($"Value kind {value.KindCase} is not supported")
            };

            V resultObj = (V)mappedValue;

            return resultObj;
        }
    }
}
