using CargoTrack.Server.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Server.Domain.Cargos
{
    public sealed class Cargo:Entity
    {
        public Person Sender { get; set; } = default!;
        public Person Receiver { get; set; }=default!;
        public Address DeliveryAddress { get; set; } = default!;
        public CargoInformation CargoInformation { get; set; } = default!;
        public CargoStatusEnum Status { get; set; } = default!;
    }
}
