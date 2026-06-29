using Agenda.Application.Common.Interfaces;
using Agenda.Application.Common.Messages;
using Agenda.Application.Events.Commands;
using Agenda.Domain;
using FluentAssertions;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Agenda.Application.UnitTests.Events.Commands;

public class CreateEventCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;
    private readonly CreateEventCommandHandler _handler;

    public CreateEventCommandHandlerTests()
    {
        // 1. ARRANGE: Inițializăm simulările (Mock-urile)
        _dbContextMock = new Mock<IAppDbContext>();
        _publishEndpointMock = new Mock<IPublishEndpoint>();

        // Simulăm DbSet-ul de Events pentru a nu primi NullReferenceException
        var mockDbSet = new Mock<DbSet<AgendaEvent>>();
        _dbContextMock.Setup(x => x.Events).Returns(mockDbSet.Object);

        // Injectăm dependențele mock-uite în handlerul real (CORECTAT: Ordina potrivită)
        _handler = new CreateEventCommandHandler(_publishEndpointMock.Object, _dbContextMock.Object);
    }

    [Fact]
    public async Task Handle_Should_CreateSaveAndPublishEvent_WhenCommandIsValid()
    {
        // 1. ARRANGE: Pregătim o comandă validă cu exact 2 argumente (CORECTAT)
        var command = new CreateEventCommand("Concert Rock", "afis.jpg");
        var cancellationToken = CancellationToken.None;

        // 2. ACT: Executăm logica din Application
        var resultId = await _handler.Handle(command, cancellationToken);

        // 3. ASSERT: Verificările sistemului

        // A. Ne asigurăm că s-a întors un ID valid generat de clasa ta AgendaEvent.Create
        resultId.Should().NotBeEmpty();

        // B. Verificăm că s-a apelat salvarea în baza de date locală (Postgres)
        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        // C. Verificăm că MassTransit a trimis evenimentul către RabbitMQ cu datele corecte
        _publishEndpointMock.Verify(
            x => x.Publish<EventCreatedEvent>(
                It.Is<EventCreatedEvent>(m => m.EventId == resultId && m.Title == command.Title && m.ImageUrl == command.ImageUrl),
                cancellationToken),
            Times.Once);
    }
}