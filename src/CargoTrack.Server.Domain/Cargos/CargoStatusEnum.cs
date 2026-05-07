using Ardalis.SmartEnum;

namespace CargoTrack.Server.Domain.Cargos
{
    public sealed class CargoStatusEnum : SmartEnum<CargoStatusEnum>
    {
        public static CargoStatusEnum Pending = new CargoStatusEnum("Pending",0);
        public static CargoStatusEnum Shipped = new CargoStatusEnum("Shipped",1);

        public static CargoStatusEnum OnItsWay = new CargoStatusEnum("OnItsWay", 2);
        public static CargoStatusEnum ArrivedDeliveryBranch = new CargoStatusEnum("ArrivedDeliveryBranch", 3);
        public static CargoStatusEnum OnItsWayForDelivered = new CargoStatusEnum("OnItsWayForDelivered", 4);
        public static CargoStatusEnum Delivered = new CargoStatusEnum("Delivered", 5);
        public static CargoStatusEnum NoOneFindInTheAddress = new CargoStatusEnum("NoOneFindInTheAddress", 6);
       
        public static CargoStatusEnum  Cancelled= new CargoStatusEnum("OnItsWay", 7);

        public CargoStatusEnum(string name, int value) : base(name, value)
        {
        }
    }
}
