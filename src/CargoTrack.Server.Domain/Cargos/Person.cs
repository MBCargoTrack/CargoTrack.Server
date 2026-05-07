namespace CargoTrack.Server.Domain.Cargos
{
    public sealed record Person(
        string Name,
        string Surname,
        string Pin,
        string Email,
        string PhoneNumber
        );
}
