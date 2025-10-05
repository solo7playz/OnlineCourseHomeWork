using Homework.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Homework
{
    class OnlineCoursesContext
    {
        public List<Students> students { get; set; }
        public List<Rewiews> rewiews { get; set; }
        public List<Courses> courses { get; set; }
        public List<Teachers> terachers { get; set; }
        private readonly string _connectionString = "Server=myServerAddress;Database=myDataBase;Trusted_Connection=True;TrustConnectionCertificate=True;";
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelBuilder(modelBuilder);
            modelBuilder.Entity<Dishcs>().HasKey(d => d.Id);
            modelBuilder.Entity<Dishcs>().Property(d => d.Name).IsRequired().HasMaxLength(100).HasColumnType("string");
        }
    }
}
