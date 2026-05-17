using GrpcService1;
using GrpcTestContract;
using Microsoft.EntityFrameworkCore;

namespace GrpcTestService
{
    public class TestDbContext : DbContext
    {
        public DbSet<Hello> HelloSet { get; set; }

        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options)
        {
        }
    }
}
