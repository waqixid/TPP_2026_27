using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

public class AmusementPark{
    private int budget; //в начале игры задается конструктором по умолчанию
    private int day; //текущий день игры
    private Attraction[] attracts; //масситв всех аттракционов
    public AmusementPark() //конструктор по умолчанию
    {
        budget = 5000;
        day = 1;
        attracts = new Attraction[30];
    }
    public int Budget //свойство для чтения и изменения
    {
        get { return budget; }
        set { budget = value; }
    }
    public int Day //для чтения и записи
    {
        get { return day; }
        set 
        { 
            try
            { 
                if (value > 1 && value-day==1) day = value;
                if (value < 1 ) throw new Exception(@"День не ниже 1");
                if (value-day==1) throw new Exception(@"День может изменяться только на единицу");
            }
            catch(Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
    }
    public Attraction this[int i] //индексатор с проверками для возвращения и записи аттракционов из массива
    {
        get
        { 
            try
            {
                if (i >= attracts.Length-1) throw new Exception("Такого аттракциона нет!");
                return attracts[i]; 
            }
            catch(Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
        }
        set
        { 
            try
            {
                if (i >= attracts.Length-1) throw new Exception(@"Такого аттракциона нет!");
                attracts[i]=value; 
            }
            catch(Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
    }
    public void BuyAttraction(Attraction attract)//покупка аттракциона по бюджету и лимиту аттракционов
    {
        if (Attraction.AttractNum >= attracts.Length)
        {
            Console.WriteLine("В парке больше нет свободного места (максимум 30)!");
        }
        else if (budget < attract.Price)
        {
            Console.WriteLine("Недостаточно средств для покупки!");
        }
        else{
        budget -= attract.Price;
        attracts[Attraction.AttractNum] = attract;
        Attraction.AttractNum++;
        Console.WriteLine($"Куплен аттракцион: {attract.Name}!");
        }
    }
    public void SellAttraction(int i) //добавление SellPrice в бюджет и удаление аттракциона
    {
        int sellPrice = attracts[i].SellPrice;
        budget += sellPrice;
        Console.WriteLine($"Аттракцион {attracts[i].Name} продан за {sellPrice}.");
        RemoveAttractionAt(i);
    }
    public void RepairAttraction(int i) //вызорв repair по бюджету
    {
        int cost = attracts[i].GetRepairCost;
        if (cost == 0)
        {
            Console.WriteLine("Аттракцион в идеальном состоянии и не требует ремонта.");
            return;
        }
        else if (budget < cost)
        {
            Console.WriteLine($"Недостаточно средств для ремонта! Нужно: {cost}");
            return;
        }
        else
        {
            budget -= cost;
            attracts[i].Repair();
            Console.WriteLine($"Аттракцион {attracts[i].Name} отремонтирован за {cost}!");
        }
    }
    public void RemoveAttractionAt(int i) // Вспомогательный метод удаления со сдвигом массива влево, чтобы не было "дыр" (null)
    {
        for (int j = i; j < Attraction.AttractNum - 1; j++)
        {
            attracts[j] = attracts[j + 1];
        }
        attracts[Attraction.AttractNum - 1] = null;
        Attraction.AttractNum--;
    }
    public void IsDurabilityOk(){
        for(int i = 0; i < Attraction.AttractNum; i++)
        {
            if (!attracts[i].IsOperational)
            {
                Console.WriteLine($"Атрракцион №{attracts[i].ID} \"{attracts[i].Name}\" достиг нулевого уровня выносливости, поэтому он самоуничтожился");
                RemoveAttractionAt(i);
            }
        }
    }
    public void Print()
    {
        Console.WriteLine("Бюджет парка: "+Budget);
        for(int i = 0; i< Attraction.AttractNum; i++)
        {
            Console.WriteLine($"{i}) Аттракцион №{attracts[i].ID} \"{attracts[i].Name}\"; прибыль за продажу: {attracts[i].SellPrice}; ежедневные издержки: {attracts[i].Maintenance}; вместимость: {attracts[i].Capacity}; прибыль/запуск: {attracts[i].Profit}; выносливость: {attracts[i].Durability}");
        }
    }
}

public class Attraction{
    public const int wearConst = 5; //на сколько уменьшается выносливость за 1 запуск
    private static int attractNum = 0; //кол-во аттракционов, с каждым вызовом конструктора увеличивается на 1
    private string name; //тип аттракциона
    private int id; // уникальный номер аттракциона, который будет выдаваться при создании
    private int price;
    private int maintenance; //ежедневные затраты на 1 аттракцион
    private int capacity;
    private int profit; //прибыль за 1 запуск аттракциона
    private byte durability; //процент "здоровья"; уменьшается из-за "запусков" аттракционов (зависит от кол-ва посетителей, равномерно распределяется на все аттракционы)
    //далее публичные св-ва только для чтения для всех этих полей
    public static int AttractNum
    {
        get{ return attractNum;}
        set
        {
            try
            { 
                if (value >= 0) attractNum = value;
                else throw new Exception(@"Кол-во аттракционов не может быть отрицательным");
            }
            catch(Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
    }
    public string Name
    {
        get{ return name;}
    }
    public int ID
    {
        get{ return id;}
    }
    public int Price
    {
        get{return price;}
    }
    public int Maintenance
    {
        get{ return maintenance;}
    }
     public int Capacity
    {
        get{return capacity;}
    }
    public int Profit
    {
        get{return profit;}
    }
    public byte Durability
    {
        get{ return durability;}
        set
        {
            if(value>0) durability = value;
            else if(value>100) durability=100;
            else durability = 0;
        }
    }
    public bool IsOperational //проверка больше ли здоровье нуля, иначе удаление, только для чтения
    {
        get
        {
            if(durability>0) return true;
            else return false;
        }
    }
    public int SellPrice //цена при продаже, только для чтения
    {
        get{ return price/100*70*durability/100;}
    }
    public Attraction(string name, int price, int maintenance, int capacity, int profit)
    {
        this.name = name;
        this.price = price;
        this.maintenance = maintenance;
        this.capacity = capacity;
        this.profit = profit;
        durability = 100;
        id = Attraction.AttractNum + 1;
    }
    public int Income(int visitors) //прибыль полученная за кол-во посетителей
    {
        int money = visitors/capacity*profit;
        if(visitors%capacity>0) money += profit;
        return money;
    }
    public void ApplyWear() //уменьшение прочности
    {
        Durability-=wearConst;
    }
    public int GetRepairCost //рассчитывает стоимость ремонта (ранний ремонт стоит дешевле, чем капитальный ремонт сломанного аттракциона)
    {
        get
        { 
            return (100-Durability)*price/100;
        }
    }
    public void Repair() //восстановление прочности
    {
        Durability = 100;
    }
}

internal class Program
{
    static Random rnd = new Random();
    private static void Main(string[] args)
    {
        int people;
        int num;
        int tax;

        AmusementPark park = new AmusementPark();
        string n ="";
        while(((park.Budget >= -10000 && Attraction.AttractNum>0)||(park.Budget>500 && Attraction.AttractNum==0))&&(n!="0"))
        {
            Console.WriteLine("День: "+ park.Day+"   Бюджет до прихода посетителей: "+park.Budget);
            people = rnd.Next(Attraction.AttractNum*5, Attraction.AttractNum*10);
            Console.WriteLine("Кол-во посетителей сегодня: "+ people);
            tax = 500 * (Attraction.AttractNum+1);

            if (Attraction.AttractNum > 0)
            {
                for (int i =0; i< Attraction.AttractNum; i++)
                {
                    park.Budget+= park[i].Income(people);
                    park[i].ApplyWear();
                    park.Budget -= park[i].Maintenance;
                }
                park.IsDurabilityOk();
                park.Budget -= tax;
                Console.WriteLine($"Был снят налог на собственность в кол-ве {tax}");
                Console.WriteLine("Конец дня: ");
                park.Print();
            }
            
            if (Attraction.AttractNum > 0)
            {
                Console.WriteLine("Если вы хотите завершить игру, напишите 0. Или выберите какую-то из команд (число): 1) купить новый аттракцион; 2) продать аттракцион; 3) отремонтировать аттракцион. Любое другое значение - ничего не делать");
                n = Console.ReadLine();
                if(n=="0") break;
                switch (n)
                {
                    case "1":
                    num = 1;
                    while (num != 0)
                    {
                        park = Store(ref num, park);
                    }
                    break;
                    case "2":
                    num = 1;
                    while (num != 0)
                    {
                        Console.WriteLine("Какой аттракцион вы хотите продать? Напишите номер (число перед скобкой). Чтобы выйти из окна продажи, напишите 0");
                        Console.WriteLine();
                        park.Print();
                        try
                        {
                            num = int.Parse(Console.ReadLine());
                            if(num<1 || num>Attraction.AttractNum) continue;
                            Console.WriteLine("Вы точно хотите сделать это? Да - 1, нет - любое другое  значение");
                            string n1 = Console.ReadLine();
                            if(n1!="1"){ num=-1;}
                            if (num != -1)
                            {
                                park.SellAttraction(num-1);
                            }
                        }
                        catch(Exception err)
                        {
                            Console.WriteLine(err.Message);
                        }
                    }
                    break;
                    case "3":
                    num = 1;
                    while (num != 0)
                    {
                        Console.WriteLine("Какой аттракцион вы хотите починить? Напишите номер (число перед скобкой). Чтобы выйти из окна починки, напишите 0");
                        Console.WriteLine();
                        park.Print();
                        try
                        {
                            num = int.Parse(Console.ReadLine());
                            if(num<1 || num>Attraction.AttractNum) continue;
                            Console.WriteLine("Цена ремонта: "+park[num-1].GetRepairCost);
                            Console.WriteLine("Вы точно хотите сделать это? Да - 1, нет - любое другое значение");
                            string n1 = Console.ReadLine();
                            if(n1!="1"){ num=-1;}
                            if (num != -1)
                            {
                                park.RepairAttraction(num-1);
                            }
                        }
                        catch(Exception err)
                        {
                            Console.WriteLine(err.Message);
                        }

                    }
                    break;
                }
            }
            else
            {
                Console.WriteLine("Если вы хотите завершить игру, напишите 0. Или выберите какую-то из команду (число): 1) купить новый аттракцион. Любое другое значение - ничего не делать");
                n = Console.ReadLine();
                if(n=="0") break;
                if(n=="1")
                {
                    num = 1;
                    while (num != 0)
                    {
                        park = Store(ref num, park);
                    }
                }
            }
            park.Day+=1;
        }
        if ((park.Budget < -10000)||(park.Budget<500 && Attraction.AttractNum==0))
        {
            Console.WriteLine("Вы проиграли! Ваш бюджет достиг бездны. Вы никогда не выйдете из долгов. Надо начинать новую жизнь. ");
        }
    }
    
    public static AmusementPark Store(ref int num, AmusementPark park)
    {
        Console.WriteLine("Вы вошли в магазин! Выберите номер указанных далее аттракционов для покупки. Если впишете 0, то вы выйдете из магазина");
        Console.WriteLine("1 - Американские горки; цена покупки: 20 000; ежедневные издержки: 1 500; вместимость: 20; прибыль/запуск: 2 000");
        Console.WriteLine("2 - Колесо обозрения; цена покупки: 15 000; ежедневные издержки: 300; вместимость: 100; прибыль/запуск: 800");
        Console.WriteLine("3 - Карусель; цена покупки: 5 000; ежедневные издержки: 150; вместимость: 10; прибыль/запуск: 200");
        Console.WriteLine("4 - Силомер; цена покупки: 1 500; ежедневные издержки: 20; вместимость: 2; прибыль/запуск: 30");
        Console.WriteLine("5 - Тир; цена покупки: 500; ежедневные издержки: 10; вместимость: 3; прибыль/запуск: 24");
        Console.WriteLine();
        Console.WriteLine("Бюджет парка: "+park.Budget);
        try
        {
            num = int.Parse(Console.ReadLine());

            if(num < 1 || num >5) return park;
            Console.WriteLine("Вы точно хотите сделать это? Да - 1, нет - любое другое значение");
            string n1 = Console.ReadLine();
            if(n1!="1"){ num=-1;}
        
            switch(num)
            {
        
                case 1:
                    park.BuyAttraction(new Attraction("Американские горки", 20000, 1500, 20, 2000));
                break;

                case 2:
                    park.BuyAttraction(new Attraction("Колесо обозрения", 15000, 300, 100, 800));
                break;

                case 3:
                    park.BuyAttraction(new Attraction("Карусель", 5000, 150, 10, 200));
                break;

                case 4:
                    park.BuyAttraction(new Attraction("Силомер", 1500, 20, 2, 30));
                break;

                case 5:
                    park.BuyAttraction(new Attraction("Тир", 500, 10, 3, 24));
                break;
            }
        }
        catch(Exception err)
        {
            Console.WriteLine(err.Message);
        }
        return park;
    }

}