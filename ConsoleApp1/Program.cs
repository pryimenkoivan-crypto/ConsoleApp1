Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введіть назву будівлі: ");
string sName = Console.ReadLine();
Console.Write("Введіть адресу: ");
string sAddress = Console.ReadLine();
Console.Write("Введіть кількість поверхів: ");
string sFloors = Console.ReadLine();
Console.Write("Введіть площу (м²): ");
string sArea = Console.ReadLine();
Console.Write("Введіть рік побудови: ");
string sYear = Console.ReadLine();
Console.Write("Введіть ціну (грн): ");
string sPrice = Console.ReadLine();

Console.Write("Чи є ліфт? (y-так, n-ні): ");
ConsoleKeyInfo keyHasElevator = Console.ReadKey();
Console.WriteLine();

Console.Write("Чи є парковка? (y-так, n-ні): ");
ConsoleKeyInfo keyHasParking = Console.ReadKey();
Console.WriteLine();

Building OurBuilding = new Building();
OurBuilding.Name = sName;
OurBuilding.Address = sAddress;
OurBuilding.Floors = int.Parse(sFloors);
OurBuilding.Area = double.Parse(sArea);
OurBuilding.Year = int.Parse(sYear);
OurBuilding.Price = double.Parse(sPrice);
OurBuilding.HasElevator = keyHasElevator.Key == ConsoleKey.Y ? true : false;
OurBuilding.HasParking = keyHasParking.Key == ConsoleKey.Y ? true : false;

double PricePerSquareMeter = OurBuilding.GetPricePerSquareMeter();

Console.WriteLine();
Console.WriteLine(" ");
Console.WriteLine("Дані про об`єкт: ");
Console.WriteLine("Назва: " + OurBuilding.Name);
Console.WriteLine("Адреса: " + OurBuilding.Address);
Console.WriteLine("Кількість поверхів: " + OurBuilding.Floors);
Console.WriteLine("Площа: " + OurBuilding.Area.ToString("0.0") + " м²");
Console.WriteLine("Рік побудови: " + OurBuilding.Year);
Console.WriteLine("Ціна: " + OurBuilding.Price.ToString("0.0") + " грн");
Console.WriteLine(OurBuilding.HasElevator ? "Є ліфт" : "Немає ліфта");
Console.WriteLine(OurBuilding.HasParking ? "Є парковка" : "Немає парковки");
Console.WriteLine();
Console.WriteLine("Ціна за м²: " + PricePerSquareMeter.ToString("0.0") + " грн/м²");

class Building
{
    public string Name;
    public string Address;
    public int Floors;
    public double Area;
    public int Year;
    public double Price;
    public bool HasElevator;
    public bool HasParking;

    public double GetPricePerSquareMeter()
    {
        return Price / Area;
    }
}