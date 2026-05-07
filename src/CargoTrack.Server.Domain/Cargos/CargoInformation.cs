namespace CargoTrack.Server.Domain.Cargos
{
    public sealed record CargoInformation(
        CargoTypeEnum Type,
        decimal Height,
        decimal Weight
        );
}
