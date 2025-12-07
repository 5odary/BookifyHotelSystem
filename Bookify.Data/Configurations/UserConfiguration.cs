using Bookify.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Bookify.Data.Configurations
    {
        public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
        {
            public void Configure(EntityTypeBuilder<ApplicationUser> builder)
            {
                builder.HasKey(u => u.Id);

                builder.Property(u => u.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                builder.Property(u => u.LastName)
                    .IsRequired()
                    .HasMaxLength(50);

                builder.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                builder.Property(u => u.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(200);

                builder.Property(u => u.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(15);

                builder.Property(u => u.Role)
                    .HasDefaultValue("User")
                    .HasMaxLength(20);

            
                builder.HasMany(u => u.Bookings)
                       .WithOne(b => b.User)
                       .HasForeignKey(b => b.UserId)
                       .OnDelete(DeleteBehavior.Cascade);
            }
        }
   
}
