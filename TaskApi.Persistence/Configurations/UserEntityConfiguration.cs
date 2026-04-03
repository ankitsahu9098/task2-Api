using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Persistence.Configurations
{
    public sealed class UserEntityConfiguration
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(s => s.Id);
            builder
                .Property(s => s.Userid)
                .IsRequired()
                .HasMaxLength(50);

            builder
                .Property(s => s.Password)
                .IsRequired()
                .HasMaxLength(50);
            builder
                .Property(s => s.Name);
        }
    }
}
