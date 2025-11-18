
public class PizzaMenu
{
    #region instancefield
    private Dictionary<int, Pizza> _pizzaMenu;
    #endregion

    #region Constructor
    public PizzaMenu()
    {
        _pizzaMenu = new Dictionary<int, Pizza>();
    }

    #endregion

    #region Methods
    public void CreatePizza(string name, int nr, double prize, PizzaSize size, string description, bool isVegan)
    {
        Pizza pizza = new Pizza(nr, name, prize, size, isVegan, description);
        if (!_pizzaMenu.ContainsKey(nr))
        {
            _pizzaMenu.Add(nr, pizza);
        }
        else
        {
            Console.WriteLine("A Pizza with this number already exists");
        }
    }

    public bool DeletePizza(int pizzaID)
    {
        if (_pizzaMenu.ContainsKey(pizzaID))
        {
            _pizzaMenu.Remove(pizzaID);
            return true;
        }
        return false;
    }

    public void PrintPizzaMenu()
    {
        foreach (var pizza in _pizzaMenu.Values)
        {
            Console.WriteLine(pizza.PrintInfo());
        }
    }

    public void SearchPizza(int pizzaID)
    {
        if (_pizzaMenu.ContainsKey(pizzaID))
        {
            Pizza found = _pizzaMenu[pizzaID];
            Console.WriteLine(found.PrintInfo());
        }
        else
        {
            Console.WriteLine("Pizza not found.");
        }
    }

    public void UpdatePizzaPrice(int pizzaID, double newPrice)
    {
        if (_pizzaMenu.ContainsKey(pizzaID))
        {
            _pizzaMenu[pizzaID].Price = newPrice;
        }
    }
    #endregion
}
