using Grpc.DynamicFilters.Linq.Server;
using Grpc.DynamicFilters.Linq.Server.MethodsInfos;
using GrpcTestContract;
using GrpcTestService;
using GrpcTestService.Services;
using Microsoft.EntityFrameworkCore;

namespace GrpcService1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddGrpc();
            builder.Services.AddDbContext<TestDbContext>(c => c.UseInMemoryDatabase("testdb"));
            builder.Services.AddSingleton<MethodInfoValueToMethodInfoConverter>();
            builder.Services.AddScoped(typeof(NodeExpressionConverter<>));
            
            
            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var dbcontext = scope.ServiceProvider.GetService<TestDbContext>();
                dbcontext.HelloSet.Add(new Hello { Id = 1, Name = $"Test{1}", Value = 1.23 });
                dbcontext.HelloSet.Add(new Hello { Id = 2, Name = $"Test{2}", Value = 2.23 });
                dbcontext.HelloSet.Add(new Hello { Id = 3, Name = $"Test{3}", Value = 3.23 });
                dbcontext.HelloSet.Add(new Hello { Id = 10, Name = $"Test{10}", Value = 10.23 });
                dbcontext.HelloSet.Add(new Hello { Id = 11, Name = $"Test{11}", Value = 11.23 });
                dbcontext.HelloSet.Add(new Hello { Id = 12, Name = $"Test{12}", Value = 12.23 });
                dbcontext.HelloSet.Add(new Hello { Id = 13, Name = $"Test{13}", Value = 13.23 });
                dbcontext.HelloSet.Add(new Hello { Id = 19, Name = $"Test{19}", Value = 19.23 });
                dbcontext.SaveChanges();
            }


            // Configure the HTTP request pipeline.
            app.MapGrpcService<GreeterService>();
            app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

            app.Run();
        }
    }
}
