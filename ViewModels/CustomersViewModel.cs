using Atlas.Models;
using Atlas.Services;
using System.Collections.ObjectModel;

namespace Atlas.ViewModels;

public class CustomersViewModel
{
    private readonly CustomerService _customerService;

    public ObservableCollection<Customer> Customers { get; set; }

    public CustomersViewModel(CustomerService customerService)
    {
        _customerService = customerService;

        Customers = new ObservableCollection<Customer>();

        LoadCustomers();
    }

    public void LoadCustomers()
    {
        Customers.Clear();

        foreach (var customer in _customerService.GetAll())
        {
            Customers.Add(customer);
        }
    }
}