/*
Part 01: Theoretical Questions

Q1 a) Abstraction means showing only what is important (what an object does)
   and hiding how it does it. Example: we use a car by pedals and steering
   wheel without knowing how the engine works.

Q1 b) It is one of the four pillars because it makes big programs simpler. We
   can work with general types (like Shipment) and not worry about the
   details, and we can add new types later without changing the old code.

Q2 a) An abstract class can have fields, constructors and normal methods with
   code, plus abstract members without code. A class can inherit from only one
   class. An interface only describes a contract (members without code), and a
   class can implement many interfaces.

Q2 b) We choose an interface when different classes that are not related (not
   from the same parent) must share the same ability, like ITrackable and
   IInsurable, or when the class already has a parent class.

Q2 c) No, a class cannot inherit from multiple abstract classes (C# allows only
   one parent class). Yes, a class can implement multiple interfaces.
*/

Console.Write("Enter Delivery Center Name: ");
string centerName = Console.ReadLine();
DeliveryCenter center = new DeliveryCenter(centerName);

Console.WriteLine("\nEnter Standard Shipment Data");
Console.Write("Tracking Code: ");
string code1 = Console.ReadLine();
Console.Write("Description: ");
string desc1 = Console.ReadLine();
decimal weight1;
Console.Write("Weight: ");
while (!decimal.TryParse(Console.ReadLine(), out weight1))
{
    Console.Write("Invalid number, try again: ");
}
decimal fee1;
Console.Write("Delivery Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out fee1))
{
    Console.Write("Invalid number, try again: ");
}
Console.Write("City: ");
string city1 = Console.ReadLine();
Console.Write("Street: ");
string street1 = Console.ReadLine();
int building1;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building1))
{
    Console.Write("Invalid number, try again: ");
}
DeliveryAddress address1 = new DeliveryAddress(city1, street1, building1);
StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1, address1);

Console.WriteLine("\nEnter Express Shipment Data");
Console.Write("Tracking Code: ");
string code2 = Console.ReadLine();
Console.Write("Description: ");
string desc2 = Console.ReadLine();
decimal weight2;
Console.Write("Weight: ");
while (!decimal.TryParse(Console.ReadLine(), out weight2))
{
    Console.Write("Invalid number, try again: ");
}
decimal fee2;
Console.Write("Delivery Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out fee2))
{
    Console.Write("Invalid number, try again: ");
}
Console.Write("City: ");
string city2 = Console.ReadLine();
Console.Write("Street: ");
string street2 = Console.ReadLine();
int building2;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building2))
{
    Console.Write("Invalid number, try again: ");
}
DeliveryAddress address2 = new DeliveryAddress(city2, street2, building2);
decimal extraFee;
Console.Write("Extra Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out extraFee))
{
    Console.Write("Invalid number, try again: ");
}
ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2, address2, extraFee);

Console.WriteLine("\nEnter International Shipment Data");
Console.Write("Tracking Code: ");
string code3 = Console.ReadLine();
Console.Write("Description: ");
string desc3 = Console.ReadLine();
decimal weight3;
Console.Write("Weight: ");
while (!decimal.TryParse(Console.ReadLine(), out weight3))
{
    Console.Write("Invalid number, try again: ");
}
decimal fee3;
Console.Write("Delivery Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out fee3))
{
    Console.Write("Invalid number, try again: ");
}
Console.Write("City: ");
string city3 = Console.ReadLine();
Console.Write("Street: ");
string street3 = Console.ReadLine();
int building3;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building3))
{
    Console.Write("Invalid number, try again: ");
}
DeliveryAddress address3 = new DeliveryAddress(city3, street3, building3);
Console.Write("Destination Country: ");
string country = Console.ReadLine();
decimal customsFee;
Console.Write("Customs Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out customsFee))
{
    Console.Write("Invalid number, try again: ");
}
InternationalShipment international = new InternationalShipment(code3, desc3, weight3, fee3, address3, country, customsFee);

center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine("Delivery Center");
Console.WriteLine("========================================");
Console.WriteLine();
center.PrintAllShipments();

Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine("Tracking Status");
Console.WriteLine();
center.PrintTrackingStatuses();

Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine("Insurance");
Console.WriteLine();
Console.Write("Standard Shipment ");
DeliveryReport.PrintInsurance(standard);
Console.WriteLine();
Console.Write("Express Shipment ");
DeliveryReport.PrintInsurance(express);
Console.WriteLine();
Console.Write("International Shipment ");
DeliveryReport.PrintInsurance(international);
Console.WriteLine();

Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine("Using ITrackable[]...");
Console.WriteLine();
ITrackable[] trackables = { standard, express, international };
foreach (ITrackable item in trackables)
{
    DeliveryReport.PrintShipment(item);
}

Console.WriteLine();
Console.WriteLine("Using IInsurable[]...");
Console.WriteLine();
IInsurable[] insurables = { standard, express, international };
foreach (IInsurable item in insurables)
{
    DeliveryReport.PrintInsurance(item);
}

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");