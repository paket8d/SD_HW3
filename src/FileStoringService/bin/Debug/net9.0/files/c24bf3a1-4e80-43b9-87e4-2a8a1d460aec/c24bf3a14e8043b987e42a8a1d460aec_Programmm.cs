using System;

namespace Арина_Казазян_контрольная;
class Program
{
    static void Main(string[] args)
    {
        //казазян арина 251-1
        
        int Money;
        int Option;

        

        Console.Write("Введите баланс счета: "); //Задаем балланс
        Money = Convert.ToInt32(Console.ReadLine()); //считываем его
        Console.Write("Введите код операции. 1-Пополнить счет, 2-Снять со счета, 0-Завершить Работу: "); //Выбираем операцию
        Option = Convert.ToInt32(Console.ReadLine()); //счиываем операцию
        while (Option == 0) // пользователь хочет завершить работу
        {
            break;

        }
        while (Option == 1) 
        {
            Console.Write("Введите сумму операции: ");
            int MoneyToAdd = Convert.ToInt32(Console.ReadLine());
            Console.Write("Успешно!Текущий баланс: ");
            Console.Write(MoneyToAdd+Money); //узнаем сколько денел после пополнения
            Console.ReadKey();
            break;
            

        }
        while (Option == 2)
        {
            Console.Write("Введите сумму операции: ");
            int MoneyToRemove = Convert.ToInt32(Console.ReadLine());
            if (MoneyToRemove <= Money)// проверяем что сумма которую хотим снять не превосходит количество исходных дене
            {
                Console.Write("Успешно!Текущий баланс: ");
                Console.Write(Money - MoneyToRemove);// узнаем сколько денег после снятия
                Console.ReadKey();
                break;
            }
            else
            {
                Console.WriteLine("Ошибка! Недостаточно средств.");// выдаем ошибку если сумма снятия больше чем есть
                Console.ReadKey();
                break;
                   
            }
        }
    }
}

