
    public class UML2Tester
    {

        public CustomerFile Customers { get; set; }
        public PizzaMenu Menu { get; set; }

        public UML2Tester(CustomerFile customerFile, PizzaMenu pizzaMenu)
        {
            Customers = customerFile;
            Menu = pizzaMenu;
        }

        public void RunTest()
        {
        Console.WriteLine("Adding 4 customers to the customerfile");
        Customers.CreateCustomer(1, "Hans", "45783473", "hans@gmail.com");
        Customers.CreateCustomer(2, "Sarah", "29384756", "sarah@gmail.com");
        Customers.CreateCustomer(3, "Michael", "12345678", "michael@gmail.com");
        Customers.CreateCustomer(4, "Sarah", "29384757", "sarah2@gmail.com");
        Console.WriteLine();

        Console.WriteLine("Printing out the list of customers");
        Customers.PrintCustomers();
        Console.WriteLine();

        Console.WriteLine("Searching for customers with the name of Sarah");
        Customers.SearchCustomer("Sarah");
        Console.WriteLine();

        Console.WriteLine("Deleting customer with the ID of 2 and printing out the customer list");
        Customers.DeleteCustomer(2);
        Customers.PrintCustomers();
        Console.WriteLine();

        Console.WriteLine("Updating the phonenumber of the customer with the customerID of 3");
        Customers.SearchCustomer("Michael");
        Customers.UpdateCustomerNumber(3, "87654321");
        Customers.SearchCustomer("Michael");
        Console.WriteLine();

        Menu.CreatePizza("Pepperoni", 1, 109, PizzaSize.Regular, "Pizza med pepperoni og ost", false);
        Menu.CreatePizza("Ost", 2, 99, PizzaSize.Small, "Pizza med ost og tomatsauce", false);
        Menu.CreatePizza("Vegan", 3, 159, PizzaSize.Family, "Pizza med vegansk ost og grøntsager", true);

        Console.WriteLine("Printing out the pizza menu");
        Menu.PrintPizzaMenu();
        Console.WriteLine();

        Console.WriteLine("Deleting pizza number 2 from the menu");
        Menu.DeletePizza(2);
        Menu.PrintPizzaMenu();
        Console.WriteLine();

        Console.WriteLine("Searching for pizza number 1 and 2");
        Menu.SearchPizza(1);
        Menu.SearchPizza(2);
        Console.WriteLine();

        Console.WriteLine("Updating the price of pizza number 1");
        Menu.UpdatePizzaPrice(1, 10000009);
        Menu.SearchPizza(1);
        }
    }

