using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using School.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Infra.Data.EntitiesConfiguration
{
    public class ScoreConfiguration : IEntityTypeConfiguration<Score>
    {
        public void Configure(EntityTypeBuilder<Score> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.EnrollmentId)
                .IsRequired();
            builder.Property(b => b.ScoreValue)
                .IsRequired();
            builder.Property(b => b.Approved)
                .IsRequired();

            builder.HasOne(b => b.Enrollment)
                .WithMany(b => b.Scores)
                .HasForeignKey(b => b.EnrollmentId);
        }
    }
}
