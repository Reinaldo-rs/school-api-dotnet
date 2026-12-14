using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using School.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Infra.Data.EntitiesConfiguration
{
    public class SchoolClassConfiguration : IEntityTypeConfiguration<SchoolClass>
    {
        public void Configure(EntityTypeBuilder<SchoolClass> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(s => s.Description)
                .IsRequired()
                .HasMaxLength(150);
            builder.Property(s => s.CourseId)
                .IsRequired();

            builder.HasOne(x => x.Course)
                .WithMany(x => x.SchoolClasses)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
