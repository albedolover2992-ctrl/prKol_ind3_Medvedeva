using System;

namespace Практическая_3._1__консоль_
{
    class Program
    {

        static void Main(string[] args)
        {
            try
            {
                // Поля
                string city;
                string street;
                string number;
                int n;

                // Вывод меню действий
                void Menu()
                {
                    Console.WriteLine("\n------ Меню ------"
                        + "\nВыберите желаемое действие: "
                        + "\n1.Добавить новый адрес"
                        + "\n2. Показать все адреса"
                        + "\n3. Изменить составные части адреса"
                        + "\n4. Удалить адрес"
                        + "\n0. Выход"
                        + "\nВыберите действие: ");
                    n = Convert.ToInt32(Console.ReadLine());
                    Action(n);
                }


                // Обработка действий
                void Action(int n)
                {
                    switch (n)
                    {
                        case 1: Add_mail(); break;
                        case 2: All_mail(); break;
                        case 3: Edit_mail(); break;
                        case 4: Del_mail(); break;
                    }
                }

                // Добавить адресс
                void Add_mail()
                {
                    Console.Write("\nВведите город: ");
                    city = Console.ReadLine();
                    Console.Write("Введите улицу: ");
                    street = Console.ReadLine();
                    Console.Write("Введите номер дома: ");
                    number = Console.ReadLine();
                    Mail _mail = new Mail(city, street, number);
                    Console.WriteLine("Данные успешно добавлены");
                    Menu();
                }

                // Все адреса
                void All_mail()
                {
                    if (Mail.GetCount() == 0)
                    {
                        Console.WriteLine("\nСписок адресов пуст");
                    }
                    else
                    {
                        Console.WriteLine("\nДанные по всем адресам: ");
                        for (int i = 0; i < Mail.GetCount(); i++)
                        {
                            Mail _mail = (Mail)Mail.mail[i];
                            Console.WriteLine(_mail.City.ToString() + " - " + _mail.Street.ToString() + " - " + _mail.Number.ToString());
                        }
                    }
                    Menu();
                }

                // Изменить адресс
                void Edit_mail()
                {
                    Console.Write("\nВведите номер адреса, который необходимо изменить: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Mail _mail = (Mail)Mail.mail[id];
                    Console.WriteLine(_mail
                        + "\n Выберите что изменить:" +
                        "\n1. Город" +
                        "\n2. Улицу" +
                        "\n3. Номер дома");
                    int n = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Введите новые данные ");
                    string new_info = Console.ReadLine();
                    _mail.edit_mail(id, n, new_info);
                    Console.WriteLine("Данные успешно изменены");
                    Menu();
                }

                // Удалить адресс
                void Del_mail()
                {
                    if (Mail.GetCount() == 0)
                    {
                        Console.WriteLine("Список адресов пуст");
                    }
                    else
                    {
                        Console.WriteLine($"\nВсего :{Mail.GetCount()} адресов");
                        Console.Write("\nВведите номер адреса, который необходимо удалить: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Mail.delite_mail(id);
                        Console.WriteLine("Данные успешно изменены");
                    }
                    Menu();
                }



                // Основная программа
                Console.WriteLine("Добро пожаловать! Вы открыли почтовый ящик");
                Menu();
                while (n != 0)
                {
                    if (n != 1 && n != 2 && n != 3 && n != 4)
                    {
                        Console.WriteLine("Данная команда отсутсвует");
                        n = Convert.ToInt32(Console.ReadLine());
                    }

                    else
                        Action(n);
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Неверный формат данных");
            }

        }
    }
}
