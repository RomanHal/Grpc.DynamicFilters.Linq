using Grpc.DynamicFilters.Linq.Client;
using Grpc.Net.Client;
using GrpcTestContract;

namespace GrpcTestClient
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using var channel = GrpcChannel.ForAddress("http://localhost:5236");
            var client = new Greeter.GreeterClient(channel);
            var source = new GrpcSource(client);
            var set = new GrpcSet<Hello>(new GrpcQueryProvider<Hello>(source));

            var count = set.Count();
            Console.WriteLine($"Records count {count}");

            var queryResult = set.Where(c => c.Id > 12).ToList();

            Console.WriteLine($"Records with id greater than 12");
            foreach(var record in queryResult)
            {
                Console.WriteLine($"Id {record.Id}, Name {record.Name}, Value {record.Value}");

            }

        }
    }
}
