public class CustomerFile
{
    #region instance fields
    private List<Customer> _customerFile;
    #endregion

    #region constructor
    public CustomerFile()
    {
        _customerFile = new List<Customer>();
    }
    #endregion

    #region methods
    public void CreateCustomer(int customerID, string name, string phoneNumber, string email)
    {
        
        Customer newCustomer = new Customer(customerID, name, phoneNumber, email);
        _customerFile.Add(newCustomer);
        Console.WriteLine($"Customer with the name of {newCustomer.Name} and CostumerID of {newCustomer.CustomerID}, has been added the customerfile.");
    }

    public void DeleteCustomer(int customerID)
    {
        foreach (var customer in _customerFile)
        {
            if (customer.CustomerID == customerID)
            {
                _customerFile.Remove(customer);
                return;
            }
        }
        Console.WriteLine("Customer not found.");
        return;
    }

    public void PrintCustomers()
    {
        foreach (var customer in _customerFile)
        {
            customer.CustomerInfo();
        }
    }

    public void SearchCustomer(string name)
    {
        foreach (var customer in _customerFile)
        {
            if (customer.Name == name)
            {
              customer.CustomerInfo();
                return;
            }
           
        }
        Console.WriteLine("Customer not found.");
    } 

    public void UpdateCustomerNumber(int customerID, string newPhoneNumber)
    {
        foreach (var customer in _customerFile)
        {
            if (customer.CustomerID == customerID)
            {
                customer.PhoneNumber = newPhoneNumber;
                return;
            }
        }
        Console.WriteLine("Customer not found.");
    }

   
    #endregion
}
