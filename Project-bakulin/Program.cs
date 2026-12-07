System.Console.WriteLine("Приложение контакт гуру приветствует вас");
void menu()
{
    
    System.Console.WriteLine("Выберите действие: ");
    System.Console.WriteLine("0 - Выйти");
    System.Console.WriteLine("1 - Добавить контакт");
    System.Console.WriteLine("2 - Позвонить");
    System.Console.WriteLine("3 - Удалить контакт");
    System.Console.WriteLine("4 - Показать все контакты");
}
List<string> contacts = new List<string>();
bool flag = true;
while (flag == true)
{
    menu();
    int num = int.Parse(Console.ReadLine());
    if (num == 0)
    {
        break;
    }

    if (num == 1)
    {

        Console.Write("Введите имя и номер контакта через запятую: ");
        string n = Console.ReadLine();
        contacts.Add(n);
        Console.WriteLine($"Контакт '{n}' добавлен");

    }
    if (num == 2)
    {
        Console.Write("Кому позвонить?");
        for (int i = 0; i < contacts.Count; i++)
        {
            System.Console.WriteLine($" {i + 1}-{contacts[i]}");
        }
        int U = int.Parse(Console.ReadLine());
        System.Console.WriteLine($" Звоним {contacts[U - 1]}");
        for (int i = 0; i < 1000000000; i++)
        {
        }
        System.Console.WriteLine("тррр");
        for (int i = 0; i < 1000000000; i++)
        {
        }
        System.Console.WriteLine("тррр");
        for (int i = 0; i < 1000000000; i++)
        {
        }        
        System.Console.WriteLine("тррр");
        for (int i = 0; i < 1000000000; i++)
        {
        }
        System.Console.WriteLine("Абонент недоступен");
    }

    if (num == 3)
    {
        Console.Write("Введите номер контакта для удаления: ");
        for (int i = 0; i < contacts.Count; i++)
        {
            System.Console.WriteLine($" {i + 1}-{contacts[i]}");
        }
        int k = int.Parse(Console.ReadLine());
        contacts.RemoveAt(k - 1);
        System.Console.WriteLine("Успешно");
    }
    if (num == 4)
    {
        Console.WriteLine("Контакты");
        for (int i = 0; i < contacts.Count; i++)
        {
            System.Console.WriteLine($" {i + 1}-{contacts[i]}");
        }
    }    
}

