using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Persistence.Configurations
{
    public sealed class QuestionEntityConfiguration
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.ToTable("Questions");

            builder.HasKey(s => s.Id);
            builder
                .Property(s => s.Title)
                .IsRequired();
            builder
                .Property(s => s.UserId)
                .IsRequired()
                .HasMaxLength(50);

        }
    }
}
