using CargoTrack.Server.Domain.Cargos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Server.Infrastructure.Configurations
{
    internal sealed class CargoConfiguration : IEntityTypeConfiguration<Cargo>
    {
        public void Configure(EntityTypeBuilder<Cargo> builder)
        {
            builder.OwnsOne(p => p.Sender);
            builder.OwnsOne(p => p.Receiver);
            builder.OwnsOne(p => p.DeliveryAddress);
            builder.OwnsOne(p => p.CargoInformation, builder =>
            {
                builder.Property(c => c.Type).HasConversion(type => type.Value , value=>CargoTypeEnum.FromValue(value)); 
            });
            builder.Property(c => c.Status).HasConversion(type => type.Value, value => CargoStatusEnum.FromValue(value));
        }
    }
}
