using SQLite;
using Atlas.Models;

namespace Atlas.Database;

public class AtlasDatabase
{
    private readonly SQLiteConnection _database;

    public AtlasDatabase(string dbPath)
    {
        _database = new SQLiteConnection(dbPath);

        // Tablolar
        _database.CreateTable<Customer>();
    }

    // Müşteri Ekle
    public int AddCustomer(Customer customer)
    {
        return _database.Insert(customer);
    }

    // Tüm Müşterileri Getir
    public List<Customer> GetCustomers()
    {
        return _database.Table<Customer>().ToList();
    }

    // Müşteri Güncelle
    public int UpdateCustomer(Customer customer)
    {
        return _database.Update(customer);
    }

    // Müşteri Sil
    public int DeleteCustomer(Customer customer)
    {
        return _database.Delete(customer);
    }
}