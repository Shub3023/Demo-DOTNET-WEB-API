using DemoApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace demo.Data.Config
{
    public class StudentConfig : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();
            builder.Property(x => x.Name).IsRequired().HasMaxLength(200).IsRequired();
            builder.Property(x => x.Email).IsRequired().HasMaxLength(500);
            builder.Property(x => x.Address).HasMaxLength(500);

            builder.HasData(new List<Student>()
            {
                new Student
                {
                    Id = 1,
                    Name = "John Doe",
                    Email = "john.doe@example.com",
                    Address = "123 Main St, Anytown, USA",
                    DOB = new DateTime(2000, 1, 1)
                },
                 new Student
                {
                    Id = 2,
                    Name = "Rio Das",
                    Email = "rio.das@example.com",
                    Address = "567 Main St, Anytown, USA",
                    DOB = new DateTime(2001, 4, 3)
                }
            });
        }
    }
}
