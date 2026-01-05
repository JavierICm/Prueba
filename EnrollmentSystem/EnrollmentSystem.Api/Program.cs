using MassTransit;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//builder.Services.AddMassTransit(x =>
//{
//    x.UsingRabbitMq((context, cfg) =>
//    {
//        var rabbitHost = builder.Configuration["RabbitMq:Host"];
//        var rabbitVirtualHost = builder.Configuration["RabbitMq:VirtualHost"];
//        var rabbitUser = builder.Configuration["RabbitMq:Authenticate:Username"];
//        var rabbitPass = builder.Configuration["RabbitMq:Authenticate:Password"];

//        cfg.Host(rabbitHost, rabbitVirtualHost, h =>
//        {
//            h.Username(rabbitUser);
//            h.Password(rabbitPass);
//        });

//        cfg.ConfigureEndpoints(context);
//    });
//});

var app = builder.Build();

app.UseHttpsRedirection();

/*
    Escenario:

    Es el día de inscripciones y miles de alumnos intentan matricularse al mismo tiempo.
    Necesitamos una API que reciba la solicitud de inscripción rápidamente y un proceso de fondo (Worker) que valide si realmente hay cupos disponibles y confirme la matrícula.

    Endpoint: POST /api/enroll
    Recibe: StudentId, CourseId.

Acción:
⦁	Registra el intento en la tabla Enrollments con estado Pending.
⦁	Envía un mensaje a RabbitMQ (ej: EnrollmentProcessingQueue) con los datos necesarios.
⦁	Retorna inmediatamente un 202 Accepted al cliente (no espera la validación de cupos).


Procesador de Matrículas (Microservicio 2 - Worker/Consumer): Escucha la cola de RabbitMQ.

Lógica de Negocio:
⦁	Lee el mensaje.
⦁	Verifica en base de datos si el curso tiene cupos disponibles.
⦁	Si hay cupo: Aumenta el CupoActual del curso y actualiza el estado del Enrollment a Confirmed.
⦁	Si NO hay cupo: Actualiza el estado del Enrollment a Rejected (y opcionalmente simula un log de "Lista de espera").

*/

//app.MapPost("/api/enroll", async (
//    [FromBody] EnrollmentRequest request,
//    [FromServices] IServiceProvider serviceProvider) =>
//{
//    return Results.Accepted(value: new
//    {
//        Message = "Solicitud recibida. Procesando matrícula...",
//        RequestId = Guid.NewGuid()
//    });
//})
//.WithName("EnrollStudent");

app.Run();