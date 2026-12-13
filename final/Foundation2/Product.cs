public class Product
{
    private string _name;

    private int _productId;

    // price per unit
    private decimal _ppu;

    private int _quantity;

public Product(string name, int productId, decimal ppu, int quantity)
    {
        _name = name;
        _productId = productId;
        _ppu = ppu;
        _quantity = quantity;
    }


    public decimal TotalCost()
    {
        return _ppu * _quantity;
    }


public string GetName()
{
    return _name;
}

public int GetProductId()
    {
        return _productId;
    }


    
}

