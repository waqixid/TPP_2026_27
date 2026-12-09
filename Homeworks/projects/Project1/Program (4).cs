
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

public class AmusementPark{
    private int budget; //в начале игры задается конструктором по умолчанию
    private int day; //текущий день игры
    private Attraction[] attracts; //масств всех аттракционов

    public AmusementPark(){
        //конструктор по умолчанию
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
        set { try{ 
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
        get { try{
            if (i >= attracts.Length-1) throw new Exception("Такого аттракциона нет!");
            return attracts[i]; }
            catch(Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
            }
        set { try{
            if (i >= attracts.Length-1) throw new Exception(@"Такого аттракциона нет!");
            attracts[i]=value; }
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
        if (budget < attract.Price)
        {
            Console.WriteLine("Недостаточно средств для покупки!");
        }
        budget -= attract.Price;
        attracts[Attraction.AttractNum-1] = attract;
        Attraction.AttractNum++;
        Console.WriteLine($"Куплен аттракцион: {attract.Name}!");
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
        Console.WriteLine("Цена за ремонт: ", cost);
        if (cost == 0)
        {
            Console.WriteLine("Аттракцион в идеальном состоянии и не требует ремонта.");
            return;
        }
        if (budget < cost)
        {
            Console.WriteLine($"Недостаточно средств для ремонта! Нужно: {cost}");
            return;
        }
        budget -= cost;
        attracts[i].Repair();
        Console.WriteLine($"Аттракцион {attracts[i].Name} отремонтирован за {cost}!");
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
        for(int i = 0; i< Attraction.AttractNum; i++)
        {
            Console.WriteLine($"Аттракцион №{attracts[i].ID} \"{attracts[i].Name}\"; прибыль за продажу: {attracts[i].SellPrice}; ежедневные издержки: {attracts[i].Maintenance}; вместимость: {attracts[i].Capacity}; прибыль/чел.: {attracts[i].Profit}; выносливость: {attracts[i].Durability}");
        }
    }
}


public class Attraction{
    public const int wearConst = 5; //на сколько уменьшается выносливость за 1 запуск

    private static int attractNum= 0;
    //кол-во аттракционов, с каждым вызовом конструктора увеличивается на 1
    private string name; //тип аттракциона
    private int id; // уникальный номер аттракциона, который будет выдаваться при создании
    private int price; 
    private int maintenance; //ежедневные затраты на 1 аттракцион
    private int capacity;
    private int profit; //прибыль уменьшается с износом
    private byte durability; //процент "здоровья"; уменьшается из-за "запусков" аттракционов (зависит от кол-ва посетителей, равномерно распределяется на все аттракционы)
    //далее публичные св-ва только для чтения для всех этих полей 
    public static int AttractNum
    {
        get{ return attractNum;}
        set
        {
            
            try{ 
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
        get{return profit*durability/100;}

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

    public int SellPrice{
        get{ return price/100*70*durability/100;}
    }


    public Attraction(string name, int price, int maintenance, int capacity, int profit){
        
        this.name = name;
        this.price = price;
        this.maintenance = maintenance;
        this.capacity = capacity;
        this.profit = profit;

    }
    
    public  int Income(int visitors){

        return visitors/capacity*profit;
    }
    public void ApplyWear()
    {

        Durability -= wearConst;
    }
    public int GetRepairCost{
        //рассчитывает стоимость ремонта (ранний ремонт стоит дешевле, чем капитальный ремонт сломанного аттракциона)
        get
        {
            return (100-Durability)*price/100;
        }
    }

    public void Repair(){
    //восстановление прочности
        Durability = 100;

    }

}

internal class Program
{
    static Random rnd = new Random();
    private static void Main(string[] args)
        {
           int people;
            AmusementPark park = new AmusementPark();
            string n ="";
            while(park.Budget >= -10000 && n!="0")
        {
            Console.WriteLine("День: ", park.Day);
            people = rnd.Next(Attraction.AttractNum*2, Attraction.AttractNum*5);


            Console.WriteLine("Если вы хотите завершить игру, напишите 0. Иначе нажмите любую другую кнопку");
            n = Console.ReadLine();
        }
        if (n != "0")
        {
            Console.WriteLine("Вы проиграли! Ваш бюджет достиг бездны. Вы никогда не выйдете из долгов. Надо начинать новую жизнь. ");
        }

        }
        
    }