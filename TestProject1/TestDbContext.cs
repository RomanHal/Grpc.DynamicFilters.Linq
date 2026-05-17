using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject1
{
    internal class TestDbContext:DbContext
    {
        public DbSet<TestObj> TestObjSet { get;set; }

        public TestDbContext(DbContextOptions<TestDbContext> options)
    : base(options)
        {
        }
    }
}
