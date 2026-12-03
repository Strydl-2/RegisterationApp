using SQLite;

namespace CetContact.Models;

[Table("Contact")]
public class PhoneContact
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100)]
    public string? Name { get; set; }

    [Ignore]
    public List<string> PhoneNumbers { get; set; } = new();

    [Ignore]
    public string PhoneNumbersDisplay => string.Join(", ", PhoneNumbers);

    [MaxLength(200)]
    public string? Email { get; set; }
}
