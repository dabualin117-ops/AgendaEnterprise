using Agenda.Domain;
using FluentAssertions;
using Xunit;

namespace Agenda.Application.UnitTests.Domain;

public class ContactDomainTests
{
    [Fact]
    public void Create_Should_InitializeContactCorrectly_WhenValidDataIsProvided()
    {
        // 1. ARRANGE (Pregătim datele de intrare)
        var firstName = "Ion";
        var lastName = "Popescu";
        var phoneNumber = "0722112233";
        var email = "ion.popescu@email.com";

        // 2. ACT (Apelăm direct metoda ta statică din entitate)
        var contact = Contact.Create(firstName, lastName, phoneNumber, email);

        // 3. ASSERT (Verificăm că încapsularea și Factory-ul funcționează perfect)
        contact.Should().NotBeNull();
        contact.Id.Should().NotBeEmpty(); // Ne asigurăm că s-a generat un Guid valid
        contact.FirstName.Should().Be(firstName);
        contact.LastName.Should().Be(lastName);
        contact.PhoneNumber.Should().Be(phoneNumber);
        contact.Email.Should().Be(email);
        contact.CreatedAt.Should().BeBefore(DateTime.UtcNow.AddSeconds(1)); // Verificăm timestamp-ul
    }
}