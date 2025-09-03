var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.SupportTickets_Server>("supporttickets-server");

builder.Build().Run();
