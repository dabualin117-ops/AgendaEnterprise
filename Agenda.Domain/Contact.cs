namespace Agenda.Domain;

public class Contact
{
    // Proprietățile sunt cu "private set" pentru a proteja datele (Încapsulare)
    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    // Constructor privat obligatoriu pentru când Entity Framework va citi datele din Postgres
    private Contact() { }

    // Metodă statică (Factory) prin care se creează un contact nou în aplicație
    public static Contact Create(string firstName, string lastName, string phoneNumber, string email)
    {
        return new Contact
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber,
            Email = email,
            CreatedAt = DateTime.UtcNow
        };
    }
}
