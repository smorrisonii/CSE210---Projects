public class Product
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _name;
    private string _productId;
    private decimal _pricePerUnit;
    private int _quantity;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Product(
        string name,
        string productId,
        decimal pricePerUnit,
        int quantity
    )
    {
        _name = name;
        _productId = productId;
        _pricePerUnit = pricePerUnit;
        _quantity = quantity;
    }

    public decimal CalculatePrice()
    {
        decimal quantity = _quantity;
        return _pricePerUnit * quantity;
    }

    public string ReturnName()
    {
        return _name;
    }

    public string ReturnProductId()
    {
        return _productId;
    }
}