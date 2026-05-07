using CargoTrack.Server.Domain.Cargos;
using FluentValidation;
using GenericRepository;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TS.Result;

namespace CargoTrack.Server.Application.Cargos
{
    public sealed record CargoCreateCommand(
        Person Sender,
        Person Receiver,
        Address DeliveryAddress,
        CargoInformationDto CargoInformation
        ):IRequest<Result<string>>;


    public sealed record CargoInformationDto(
        int CargoType,
        decimal Weight,
        decimal Height);

    public sealed class CargoCreateCommandValidator : AbstractValidator<CargoCreateCommand>
    {
        public CargoCreateCommandValidator()
        {
            RuleFor(p => p.Sender.Name).NotEmpty().WithMessage("Bir gonderen adi daxil edin");
            RuleFor(p => p.Sender.Surname).NotEmpty().WithMessage("Bir gonderen soyadi daxil edin");
            RuleFor(p => p.Receiver.Name).NotEmpty().WithMessage("Bir qebul eden adi daxil edin");
            RuleFor(p => p.Receiver.Surname).NotEmpty().WithMessage("Bir qebul eden soyadi daxil edin");
            RuleFor(p => p.DeliveryAddress.City).NotEmpty().WithMessage("Bir seher daxil edin");
            RuleFor(p => p.DeliveryAddress.District).NotEmpty().WithMessage("Bir rayon daxil edin");
            RuleFor(p => p.DeliveryAddress.FullAddress).NotEmpty().WithMessage("Bir adres daxil edin");
            RuleFor(p => p.CargoInformation.Weight).NotEmpty().WithMessage("Bir agirliq daxil edin");
            RuleFor(p => p.CargoInformation.Height).NotEmpty().WithMessage("Bir olcu daxil edin");
            RuleFor(p => p.CargoInformation.CargoType).ExclusiveBetween(0,3).WithMessage("Bir karqo tipi daxil edin");
        }
    }

    internal sealed class CargoCreateCommandHandler(ICargoRepository cargoRepository,IUnitOfWork unitOfWork) : IRequestHandler<CargoCreateCommand, Result<string>>
    {
        public async Task<Result<string>> Handle(CargoCreateCommand request, CancellationToken cancellationToken)
        {
            Cargo cargo = request.Adapt<Cargo>();
            CargoInformation cargoInformation = new(CargoTypeEnum.FromValue(request.CargoInformation.CargoType),request.CargoInformation.Height,request.CargoInformation.Weight);
            cargo.CargoInformation = cargoInformation;
            cargo.Status = CargoStatusEnum.Pending;
            cargoRepository.Add(cargo);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            //to do : burada mail ve ya sms gonderme prosesi olacaq.
            //to do : notification ucun domainevent istifade oluna biler.

            return "Kargo ugurla elave olundu.";
        }
    }
}
