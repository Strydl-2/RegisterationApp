using CetContact.Models;
using SQLite;

namespace CetContact.Data;

public class CetContactDatabase
{
    private readonly SQLiteConnection db;

    public CetContactDatabase()
    {
        try
        {
            string path = Path.Combine(
                FileSystem.AppDataDirectory,
                "contacts.db3"
            );

            db = new SQLiteConnection(path);
            db.CreateTable<PhoneContact>();
            db.CreateTable<ContactPhoneRecord>();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The contact database could not be initialized.", ex);
        }
    }

    public List<PhoneContact> GetAll()
    {
        try
        {
            List<PhoneContact> contacts =
                db.Table<PhoneContact>().OrderBy(p => p.Name).ToList();

            foreach (PhoneContact contact in contacts)
            {
                List<ContactPhoneRecord> phoneRecords = db.Table<ContactPhoneRecord>()
                    .Where(p => p.ContactId == contact.Id)
                    .ToList();

                contact.PhoneNumbers = new List<string>();

                foreach (ContactPhoneRecord phoneRecord in phoneRecords)
                {
                    contact.PhoneNumbers.Add(phoneRecord.PhoneNumber);
                }
            }

            return contacts;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Contacts could not be loaded.", ex);
        }
    }

    public void AddContact(PhoneContact contact)
    {
        try
        {
            db.Insert(contact);

            foreach (string number in contact.PhoneNumbers)
            {
                ContactPhoneRecord phone = new ContactPhoneRecord
                {
                    ContactId = contact.Id,
                    PhoneNumber = number
                };

                db.Insert(phone);
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The contact could not be added.", ex);
        }
    }

    public void Update(PhoneContact contact)
    {
        try
        {
            db.Update(contact);

            List<ContactPhoneRecord> oldPhoneNumbers = db.Table<ContactPhoneRecord>()
                .Where(p => p.ContactId == contact.Id)
                .ToList();

            foreach (ContactPhoneRecord phone in oldPhoneNumbers)
            {
                db.Delete<ContactPhoneRecord>(phone.Id);
            }

            foreach (string number in contact.PhoneNumbers)
            {
                ContactPhoneRecord phone = new ContactPhoneRecord
                {
                    ContactId = contact.Id,
                    PhoneNumber = number
                };

                db.Insert(phone);
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The contact could not be updated.", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            List<ContactPhoneRecord> phoneNumbers = db.Table<ContactPhoneRecord>()
                .Where(p => p.ContactId == id)
                .ToList();

            foreach (ContactPhoneRecord phone in phoneNumbers)
            {
                db.Delete<ContactPhoneRecord>(phone.Id);
            }

            db.Delete<PhoneContact>(id);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The contact could not be deleted.", ex);
        }
    }
}
