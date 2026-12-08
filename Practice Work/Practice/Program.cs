using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        House myHouse = new House();

        myHouse.Add(new LivingRoom(25, 2, true));
        myHouse.Add(new TechRoom(10, 0, "Кладовая"));
        myHouse.Add(new LivingRoom(18, 1, false));
        myHouse.Add(new LivingRoom(35, 3, true));

        Console.WriteLine("--- Исходное состояние дома ---");
        Console.WriteLine(myHouse);

        myHouse.SortRooms();
        Console.WriteLine("--- Дом после сортировки помещений по площади ---");
        Console.WriteLine(myHouse);

        if (!myHouse.IsTechRoom())
        {
            Console.WriteLine("Технического помещения не найдено. Добавляем котельную...");
            myHouse.Add(new TechRoom(12, 1, "Котельная"));
            myHouse.SortRooms(); 
        }
        else
        {
            Console.WriteLine("Техническое помещение уже есть в доме.");
        }

        int roomsWithBeds = myHouse.GetRooms()
                                  .OfType<LivingRoom>()
                                  .Count(r => r.HasSleepingPlaces);

        Console.WriteLine($"\nКоличество жилых комнат со спальными местами: {roomsWithBeds}");
        
        Console.WriteLine("\n--- Финальное состояние дома ---");
        Console.WriteLine(myHouse);
        
        Console.ReadLine();
    }
}