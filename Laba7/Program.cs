//
//
try
{
    Console.Write("Введите количество компьютеров: ");
    int n = int.Parse(Console.ReadLine());
    Computer[] pcs = new Computer[n];
    for (int i = 0; i < pcs.Length; i++)
    {
        Console.WriteLine($"Введите данные о {i + 1} компьютере:");
        Console.Write("Название: ");
        pcs[i].name = Console.ReadLine();
        Console.Write("Частота (ГГц): ");
        pcs[i].frequency = double.Parse(Console.ReadLine());
        Console.Write("Объем оперативной памяти (ГБ): ");
        pcs[i].ram = int.Parse(Console.ReadLine());
        Console.Write("Наличие DVD-ROM (true/false): ");
        pcs[i].dvdRom = bool.Parse(Console.ReadLine());
        Console.Write("Стоимость: ");
        pcs[i].price = decimal.Parse(Console.ReadLine());
    }
    Console.WriteLine("Компьютеры с DVD-ROM:");
    foreach (Computer pc in pcs)
    {
        if (pc.dvdRom == true)
        {
            pc.Print();
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

struct Computer
{
    public string name;
    public double frequency;
    public int ram;
    public bool dvdRom;
    public decimal price;
    public void Print()
    {
        Console.WriteLine($"{name}, {frequency} ГГц, {ram} ГБ, DVD-ROM: {dvdRom}, Цена: {price}");
    }
}