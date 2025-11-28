
try
{
    Console.Write("Введите количество футболистов:");
    int n = int.Parse(Console.ReadLine());
    futbol[] people = new futbol[n];
    for (int i = 0; i < people.Length; i++)
    {
        Console.WriteLine($"Введите данные об {i + 1} футболисте:");
        Console.Write("Введите фамилию футболиста:");
        people[i].family = Console.ReadLine();

        Console.Write("Введите дату рождения сотрудника:");
        people[i].bornDataIMesto = DateTime.Parse(Console.ReadLine());

        Console.Write("Введите амплуа футболиста:");
        people[i].amplua = Console.ReadLine();
        Console.Write("Введите количество игр футболиста:");
        people[i].kolIgr = int.Parse(Console.ReadLine());
        Console.Write("Введите количесво желтых карточек:");
        people[i].kolYellowCard = int.Parse(Console.ReadLine());
    }
    foreach (futbol emp in people)
    {
        if (emp.kolIgr)
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
struct futbol
{
    public string family;
    public DateTime bornDataIMesto;
    public string amplua;
    public int kolIgr;
    public int kolYellowCard;

}

