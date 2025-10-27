using System;

class Car
{
    private string model;
    private int speed;

    public string Model { get { return model; } set { model = value; } }

    public int Speed
    {
        get { return speed; }
        set
        {
            if (value >= 0 && value <= 300)
                speed = value;
            else
                Console.WriteLine("Скорость должна быть от 0 до 300 км/ч!");
        }
    }

    public Car(string model, int speed)
    {
        this.model = model;
        this.Speed = speed;
    }

    public void Drive()
    {
        Console.WriteLine($"{model} едет со скоростью {speed} км/ч.");
    }

    public void Stop()
    {
        speed = 0;
        Console.WriteLine($"{model} остановилась.");
    }
}

class Program
{
    static void Main()
    {
        Car car = new Car("BMW", 120);
        car.Drive();
        car.Speed = 200;
        car.Drive();
        car.Stop();

        Console.ReadLine();
    }
}