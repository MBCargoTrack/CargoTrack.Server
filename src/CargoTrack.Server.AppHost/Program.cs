using Projects;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<CargoTrack_Server_WebAPI>("cargo-track-webapi");

builder.Build().Run();
