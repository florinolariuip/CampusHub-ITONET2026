using CampusHub.Common.CQRS;
using CampusHub.Common.Errors;
using CampusHub.Domain.Common;
using CampusHub.Domain.Events;
using CampusHub.Domain.Participants;
using CampusHub.Domain.Registrations;
using CampusHub.Feature.Events.CreateEvent;
using CampusHub.Feature.Events.GetEventById;
using CampusHub.Feature.Events.GetEvents;
using CampusHub.Feature.Events.PublishEvent;
using CampusHub.Feature.Registrations;
using CampusHub.Feature.Registrations.GetMyRegistrations;
using CampusHub.Infrastructure.Persistence;
using CampusHub.Infrastructure.Persistence.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<CampusHubDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CampusHubDB")));

builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CampusHubDbContext>());
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IParticipantRepository, ParticipantRepository>();
builder.Services.AddScoped<IRegistrationRepository, RegistrationRepository>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddHandlers(typeof(Program).Assembly);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CampusHubDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();

var events = app.MapGroup("/events");
CreateEventEndpoint.Map(events);
GetEventsEndpoint.Map(events);
GetEventByIdEndpoint.Map(events);
PublishEventEndpoint.Map(events);

var registrations = app.MapGroup("/registrations");
RegisterForEventEndpoint.Map(registrations);

var participants = app.MapGroup("/participants");
GetMyRegistrationsEndpoint.Map(participants);

app.Run();
