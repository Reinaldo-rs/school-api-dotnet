using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using School.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Infra.Data.EntitiesConfiguration
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.UserId)
                .IsRequired();
            builder.Property(e => e.SchoolClassId)
                .IsRequired();

            builder.HasOne(x => x.User)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.SchoolClass)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.SchoolClassId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
