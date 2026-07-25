using Atlas.Database;
using Atlas.Models;

namespace Atlas.Services;

public class CustomerService
{
    private readonly AtlasDatabase _database;

    public CustomerService(AtlasDatabase database)
    {
        _database = database;
    }

    public List<Customer> GetAll()
    {
        return _database.GetCustomers();
    }

    public void Add(Customer customer)
    {
        _database.AddCustomer(customer);
    }

    public void Update(Customer customer)
    {
        _database.UpdateCustomer(customer);
    }

    public void Delete(Customer customer)
    {
        _database.DeleteCustomer(customer);
    }
}