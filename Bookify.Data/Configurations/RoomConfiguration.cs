using Bookify.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Data.Configurations
{
    
    
        public class RoomConfiguration : IEntityTypeConfiguration<Room>
        {
            public void Configure(EntityTypeBuilder<Room> builder)
            {
                builder.HasKey(r => r.RoomId);

                builder.Property(r => r.RoomNumber)
                    .IsRequired()
                    .HasMaxLength(10);

                builder.Property(r => r.IsAvailable)
                    .HasDefaultValue(true);

                builder.HasMany(r => r.Bookings)
                       .WithOne(b => b.Room)
                       .HasForeignKey(b => b.RoomId)
                       .OnDelete(DeleteBehavior.Restrict);
            }
        }
}
