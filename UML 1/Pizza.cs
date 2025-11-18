public enum PizzaSize
{
    Small,
    Regular,
    Large,
    Family,
}

public class Pizza
{

    #region Constructors
    public Pizza(int nr, string name, double price, PizzaSize size, bool isVegan, string ingredientDescription)
    {
        Name = name;
        Nr = nr;
        Price = price;
        Size = size.ToString();
        IsVegan = isVegan;
        IngredientDescription = ingredientDescription;
    }

    #endregion

    #region Properties
    public int Nr
    { get; }

    public string Name
    { get; }

    public double Price
    { get; set; }

    public string Size
    { get; set; }

    public bool IsVegan
    { get; set; }

    public string IngredientDescription
    { get; set; }

    public string VeganInfo
    {
        get
        {
            if (IsVegan)
            {
                return "This pizza is vegan.";
            }
            else
            {
                return "This pizza is not vegan.";
            }
        }
    }

    #endregion

    #region Methods
    public string PrintInfo()
    {
        return $"Pizza Nr: {Nr}, Price: {Price}, Size: {Size}, IsVegan: {VeganInfo}, Ingredients: {IngredientDescription}";
    }
    #endregion
}

