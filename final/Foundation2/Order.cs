using System.Runtime.InteropServices.Marshalling;

public class Order
{
    private List<Product> _products;

    private Customer _customer;

    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }

    public decimal CalculateCost()
    {
        decimal subtotal = 0;
        decimal shippingCharge = 0;
        foreach (Product product in _products)
        {
            subtotal += product.TotalCost();
            
            
        }
            if (_customer.IfUSA())
            {
                shippingCharge += 5;
            }
            else
            {
                shippingCharge += 35;
            }
        
        return subtotal + shippingCharge;
    }
    
    public string PackingLabel()
    {
        string packingLabel = "";
        foreach (Product product in _products)
        {
            packingLabel += $"Product: {product.GetName()} \n ID: {product.GetProductId()}\n";
        }
        return packingLabel;
    }

    public string ShippingLabel()
    {
        return $"Name: {_customer.GetName()}\nAddress: {_customer.GetAddress()}";
    }

}