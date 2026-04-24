using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace Практическая_3._1__консоль_
{
    class Mail
    {
        //        Необходимо создать следующие методы класса:·
        // изменение составных частей адреса;·
        // создание и уничтожение объектов этого класса.
        //Продемонстрировать работу с этим классом. Обязательно наличие меню,
        //через которое можно проверить работу всех методов класса.



        // Поля
        string city; // Город
        string street; // Улица
        string number; // Номер дома

        static public ArrayList mail = new ArrayList();  // Адреса



        // Доступ к полям
        public string City { get { return city; } set { city = value; } }
        public string Street { get { return street; }  set { street = value; } }
        public string Number { get { return number; } set { number = value; } }



        // Возвращает количество адрессов
        static public int GetCount() { return mail.Count; }


        // Методы
        // Создание объекта и добавление его в лист
        public Mail(string _city, string _street, string _number)
        {
            city = _city;
            street = _street;
            number = _number;
            mail.Add(this);
        }

        // Удаление объекта из листа (id - порядковый номер адреса)
        static public void delite_mail(int id)
        {
            mail.RemoveAt(id);
        }



        // Изменение объекта (id - порядковый номер адреса, n - номер того, что изменить, new_info - новая информация в данном объекте)
        public void edit_mail(int id, int n, string new_info)
        {
            Mail _mail = (Mail)mail[id];
            switch (n)
            {
                case 1: _mail.City = new_info; break;
                case 2: _mail.Street = new_info; break;
                case 3: _mail.Number = new_info; break;
            }
        }
    }
}
