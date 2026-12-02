
#region Q1
//question 1
//a)the class is reference type and the struct is value type which means if we make 2 object
//of class type equal eachother and change in one of them both will be changed but in struct each of
//them will have diff value

//b)because as we said its reference type so it doesnt require that huge amount of stack memory it only needs its pointer in the stack and the data on heap

#endregion





#region Question 2

//a)shipment is the parent
//b)ExpressShipment is the child
//c)String trackingCode
//d)code size,readability,safety,easier to edit for the code

#endregion
















using System;

#region Del_adress
public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    private int _buildingNumber;
    public int BuildingNumber
    {
        get
        {
            return _buildingNumber;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("building number cant be negative !!");
                _buildingNumber = 0;
            }
            else
            {
                _buildingNumber = value;
            }
        }
    }

    public DeliveryAddress(string City, string Street, int BuildingNumber)
    {
        this.City = City;
        this.Street = Street;
        this._buildingNumber = 0;
        this.BuildingNumber = BuildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{City} , {Street} , {BuildingNumber}";
    }
}
#endregion

#region shipment
public class Shipment
{
    private string _TrackingCode;
    private string _Description;
    private decimal _weight;
    private decimal _DeliveryFee;
    private DeliveryAddress _Destination;

    public string TrackingCode
    {
        get
        {
            return _TrackingCode;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid TrackingCode.");
            }
            else
            {
                _TrackingCode = value;
            }
        }
    }

    public string Description
    {
        get
        {
            return _Description;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid Description.");
            }
            else
            {
                _Description = value;
            }
        }
    }

    public decimal Weight
    {
        get
        {
            return _weight;
        }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid Weight.");
            }
            else
            {
                _weight = value;
            }
        }
    }

    public decimal DeliveryFee
    {
        get
        {
            return _DeliveryFee;
        }
        private set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid DeliveryFee.");
            }
            else
            {
                _DeliveryFee = value;
            }
        }
    }

    public DeliveryAddress Destination
    {
        get
        {
            return _Destination;
        }
        set
        {
            _Destination = value;
        }
    }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public Shipment()
    {
    }

    public Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}
#endregion

#region StandardShipment
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}
#endregion

#region ExpressShipment
public class ExpressShipment : Shipment
{
    private decimal _ExtraFee;
    public decimal ExtraFee
    {
        get
        {
            return _ExtraFee;
        }
        set
        {
            if (value >= 0)
            {
                _ExtraFee = value;
            }
            else
            {
                Console.WriteLine("invalid extrafee");
            }
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + _ExtraFee; }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
    }
}
#endregion

#region InternationalShipment
public class InternationalShipment : Shipment
{
    private string _DestinationCountry;
    private decimal _CustomsFee;

    public string DestinationCountry
    {
        get
        {
            return _DestinationCountry;
        }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _DestinationCountry = value;
            }
            else
            {
                Console.WriteLine("invalid value");
            }
        }
    }

    public decimal CustomsFee
    {
        get
        {
            return _CustomsFee;
        }
        set
        {
            if (value >= 0)
            {
                _CustomsFee = value;
            }
            else
            {
                Console.WriteLine("invalid customs fee");
            }
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + _CustomsFee; }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
    }
}
#endregion

#region DeliveryCenter
public class DeliveryCenter
{
    public string CenterName { get; set; }
    private Shipment[] _shipments = new Shipment[20];

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= _shipments.Length)
            {
                return null;
            }
            return _shipments[index];
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
            {
                _shipments[index] = value;
            }
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return null;
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                {
                    return _shipments[i];
                }
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
        {
            return false;
        }

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < 20; i++)
        {
            if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine($"Delivery Center: {CenterName}");
        for (int i = 0; i < 20; i++)
        {
            if (_shipments[i] != null)
            {
                _shipments[i].PrintShipment();
               
            }
        }
    }
}
#endregion

#region Program
class Program
{
    static void Main()
    {
        DeliveryCenter D = new DeliveryCenter();
        Console.Write("Enter Delivery Center Name: ");
        D.CenterName = Console.ReadLine();

        Console.WriteLine("\nEnter Standard Shipment:");
        Console.Write("Tracking Code: ");
        string code1 = Console.ReadLine();
        Console.Write("Description: ");
        string desc1 = Console.ReadLine();
        Console.Write("Weight: ");
        decimal w1 = decimal.Parse(Console.ReadLine());
        Console.Write("Delivery Fee: ");
        decimal fee1 = decimal.Parse(Console.ReadLine());
        Console.Write("City: ");
        string city1 = Console.ReadLine();
        Console.Write("Street: ");
        string street1 = Console.ReadLine();
        Console.Write("Building Number: ");
        int b1 = int.Parse(Console.ReadLine());
        StandardShipment S = new StandardShipment(code1, desc1, w1, fee1, new DeliveryAddress(city1, street1, b1));

        Console.WriteLine("\nEnter Express Shipment:");
        Console.Write("Tracking Code: ");
        string code2 = Console.ReadLine();
        Console.Write("Description: ");
        string desc2 = Console.ReadLine();
        Console.Write("Weight: ");
        decimal w2 = decimal.Parse(Console.ReadLine());
        Console.Write("Delivery Fee: ");
        decimal fee2 = decimal.Parse(Console.ReadLine());
        Console.Write("Extra Fee: ");
        decimal extra = decimal.Parse(Console.ReadLine());
        Console.Write("City: ");
        string city2 = Console.ReadLine();
        Console.Write("Street: ");
        string street2 = Console.ReadLine();
        Console.Write("Building Number: ");
        int b2 = int.Parse(Console.ReadLine());
        ExpressShipment E = new ExpressShipment(code2, desc2, w2, fee2, new DeliveryAddress(city2, street2, b2), extra);

        Console.WriteLine("\nEnter International Shipment:");
        Console.Write("Tracking Code: ");
        string code3 = Console.ReadLine();
        Console.Write("Description: ");
        string desc3 = Console.ReadLine();
        Console.Write("Weight: ");
        decimal w3 = decimal.Parse(Console.ReadLine());
        Console.Write("Delivery Fee: ");
        decimal fee3 = decimal.Parse(Console.ReadLine());
        Console.Write("Destination Country: ");
        string country = Console.ReadLine();
        Console.Write("Customs Fee: ");
        decimal customs = decimal.Parse(Console.ReadLine());
        Console.Write("City: ");
        string city3 = Console.ReadLine();
        Console.Write("Street: ");
        string street3 = Console.ReadLine();
        Console.Write("Building Number: ");
        int b3 = int.Parse(Console.ReadLine());
        InternationalShipment I = new InternationalShipment(code3, desc3, w3, fee3, new DeliveryAddress(city3, street3, b3), country, customs);

        D.AddShipment(S);
        D.AddShipment(E);
        D.AddShipment(I);

        
        D.PrintAllShipments();

        Console.Write("Enter Tracking Code to Search: ");
        string searchCode = Console.ReadLine();
        Shipment found = D[searchCode];
        if (found != null)
        {
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Not Found");
        }

        Console.Write("Enter Tracking Code to Remove: ");
        string removeCode = Console.ReadLine();
        if (D.RemoveShipment(removeCode))
        {
            Console.WriteLine("Shipment Removed Successfully.");
        }
        else
        {
            Console.WriteLine("Not Found");
        }

        Console.WriteLine("\nRemaining Shipments:");
        D.PrintAllShipments();
    }
}
#endregion