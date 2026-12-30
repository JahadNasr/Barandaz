using Barandaz.Domian.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .HasConversion(id => id.Value, id => UserId.From(id))
                .ValueGeneratedNever();

            builder.OwnsOne(x => x.PhoneNumber, phone =>
            {
                phone.Property(ph => ph.Value)
                     .HasColumnName("PhoneNumber")
                     .IsRequired();

                phone.HasIndex(ph => ph.Value)
                     .HasDatabaseName("IX_User_PhoneNumber");
            });


            builder.Property(x => x.Role)
                .HasConversion(
                    role => UserRoleConvertor.ToString(role) , 
                    value => UserRoleConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.OwnsOne(x => x.RefreshToken, token =>
            {
                token.Property(text => text.Token).HasColumnName("RefreshToken").IsRequired(false);
                token.Property(ex => ex.ExpiredAt).HasColumnName("TokenExpiration");
                token.Property(va => va.IsRevoked).HasColumnName("TokenIsRevoked");
            });

            builder.OwnsOne(x => x.OtpCode, otp =>
            {
                otp.Property(o => o.Code).HasColumnName("OtpCode");
                // انقضای کد OTP — قبلاً ذخیره نمی‌شد و بعد از لود همیشه منقضی تلقی می‌شد
                otp.Property(o => o.ExpiredAt).HasColumnName("OtpExpiredAt");
            });

            builder.HasOne<Domian.Customer.Customer>()
                .WithOne()
                .HasForeignKey<Domian.Customer.Customer>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Domian.Broker.Broker>()
                .WithOne()
                .HasForeignKey<Domian.Broker.Broker>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }

    public static class UserRoleConvertor
    {
        public static string ToString(UserRole role) => role switch
        {
            UserRole.Admin => "Admin",
            UserRole.Customer => "Customer",
            UserRole.Broker => "Broker",
            UserRole.NotSet => "NotSet" ,
            _ => throw new ArgumentOutOfRangeException(nameof(role))
        };

        public static UserRole FromString(string value) => value switch
        {
            "Admin" => UserRole.Admin,
            "Customer" => UserRole.Customer,
            "Broker" => UserRole.Broker,
            "NotSet" => UserRole.NotSet ,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}
