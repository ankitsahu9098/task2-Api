using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Persistence.Configurations
{
    public sealed class AnswerEntityConfiguration
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.ToTable("Answers");

            builder.HasKey(s => s.Id);
            builder
                .Property(s => s.Title)
                .IsRequired();
        }   
 
     }
}
