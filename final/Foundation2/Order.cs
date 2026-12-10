using System.Reflection.Emit;

public class Order
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private List<Product> _products;
    private Customer _customer;
    private string _packingLabel;
    private string _shippingLabel;
    private decimal _orderPrice;
    private decimal _shippingCost;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Order(
        List<Product> products,
        Customer customer
    )
    {
        _products = products;
        _customer = customer;
        _packingLabel = GetPackingLabel();
        _shippingLabel = GetShippingLabel();
        _shippingCost = CalculateShippingCost();
        _orderPrice = CalculateOrderPrice() + _shippingCost;
    }

    private decimal CalculateOrderPrice()
    {
        decimal orderPrice = 0;

        foreach (Product product in _products)
        {
           orderPrice += product.CalculatePrice();
        }

        return orderPrice;
    }

    private decimal CalculateShippingCost()
    {
        if (_customer.LivesInTheUSA())
        {
            return 5;
        }

        else
        {
            return 35;
        }
    }

    private string GetPackingLabel()
    {
        string packingLabel = "";

        for (int i = 0; i < _products.Count; i += 1)
        {
            packingLabel += _products[i].ReturnName();
            packingLabel += " - ";
            packingLabel += "ID: " + _products[i].ReturnProductId();

            if (i != _products.Count - 1)
            {
                packingLabel += ", ";
            }
        }

        return packingLabel;
    }

    private string GetShippingLabel()
    {
        return _customer.ReturnName() + ", " + _customer.ReturnAddress();
    }

    public void DisplayOrder()
    {
        Console.WriteLine();
        Console.WriteLine($"Packing Label: {_packingLabel}");
        Console.WriteLine($"Shipping Label: {_shippingLabel}");
        Console.WriteLine($"Total Price: ${_orderPrice}");
        Console.WriteLine();
    }
}