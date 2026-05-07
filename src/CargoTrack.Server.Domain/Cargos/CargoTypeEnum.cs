using Ardalis.SmartEnum;

namespace CargoTrack.Server.Domain.Cargos
{
    public sealed class CargoTypeEnum : SmartEnum<CargoTypeEnum>
    {
        public static CargoTypeEnum Envelope = new CargoTypeEnum("Envelope", 0);
        public static CargoTypeEnum Box = new CargoTypeEnum("Box", 1);
        public static CargoTypeEnum Package = new CargoTypeEnum("Package", 1);
        public CargoTypeEnum(string name, int value) : base(name, value)
        {
        }
    }
}
