using SQLite;

namespace CetContact.Models;

[Table("ContactPhone")]
public class ContactPhoneRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int ContactId { get; set; }

    [MaxLength(30)]
    public string PhoneNumber { get; set; } = "";
}
