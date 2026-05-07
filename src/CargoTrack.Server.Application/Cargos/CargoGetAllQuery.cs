using CargoTrack.Server.Domain.Abstractions;
using CargoTrack.Server.Domain.Cargos;
using CargoTrack.Server.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Server.Application.Cargos
{
    public sealed record CargoGetAllQuery():IRequest<IQueryable<CargoGetAllQueryResponse>>;

  
    public sealed class CargoGetAllQueryResponse : EntityDto
    {
        public string SenderFullname { get; set; } = default!;
        public string ReceiverFullname { get; set; } = default!;
        public string DeliveryAddressCity { get; set; } = default!;
        public string DeliveryAddressDistrict { get; set; } = default!;
        public string CargoTypeName { get; set; } = default!;
        public string CargoStatusName { get; set; } = default!;
        public decimal Weight { get; set; }
    }

    internal sealed class CargoGetAllQueryHandler(ICargoRepository repository,
                                                  UserManager<AppUser> userManager): IRequestHandler<CargoGetAllQuery, IQueryable<CargoGetAllQueryResponse>>
    {
        public Task<IQueryable<CargoGetAllQueryResponse>> Handle(CargoGetAllQuery request, CancellationToken cancellationToken)
        {
            var response1 = repository.GetAll().ToList();
            var response = from entity in repository.GetAll()
                        join cu in userManager.Users on entity.CreateUserId equals cu.Id into cuGroup
                        from create_user in cuGroup.DefaultIfEmpty()
                        join uu in userManager.Users on entity.UpdateUserId equals uu.Id into uuGroup
                        from update_user in uuGroup.DefaultIfEmpty()

                        select new CargoGetAllQueryResponse
                        {
                            Id = entity.Id,
                            ReceiverFullname = entity.Receiver != null
                                ? entity.Receiver.Name + " " + entity.Receiver.Surname
                                : "Məlumat yoxdur",
                            SenderFullname = entity.Sender != null
                                ? entity.Sender.Name + " " + entity.Sender.Surname
                                : "Məlumat yoxdur",

                            Weight = entity.CargoInformation != null ? entity.CargoInformation.Weight : 0,
                            CargoTypeName = (entity.CargoInformation != null && entity.CargoInformation.Type != null)
                                ? entity.CargoInformation.Type.Name
                                : "Təyin edilməyib",

                            CargoStatusName = entity.Status != null ? entity.Status.Name : "Status yoxdur",

                            DeliveryAddressCity = entity.DeliveryAddress != null ? entity.DeliveryAddress.City : "Qeyd edilməyib",
                            DeliveryAddressDistrict = entity.DeliveryAddress != null ? entity.DeliveryAddress.District : "Qeyd edilməyib",

                            CreateAt = entity.CreateAt,
                            UpdateAt = entity.UpdateAt,
                            DeleteAt = entity.DeleteAt,
                            IsDeleted = entity.IsDeleted,

                            CreateUserId = entity.CreateUserId,
                            UpdateUserId = entity.UpdateUserId,
                            CreateUserName = create_user != null
                                ? create_user.FirstName + " " + create_user.LastName + " (" + create_user.Email + ")"
                                : "Sistem / Naməlum",

                            UpdateUserName = update_user != null
                                ? update_user.FirstName + " " + update_user.LastName + " (" + update_user.Email + ")"
                                : (entity.UpdateUserId == null ? "Güncəllənməyib" : "İstifadəçi tapılmadı")
                        };

           
            return Task.FromResult(response);
        }
    }
}
