public class Program
{

    public static void Main()
    {

        Console.WriteLine("Hello, Dog!");

        Dog alpha = new Dog();
        alpha.Eat();

        Console.WriteLine("Hello, Vehicle!");
        Car bMW = new Car();
        Motorcycle java = new Motorcycle();
        bMW.Start();
        java.Start();

        EmailNotification email = new EmailNotification();
        SmsNotification sms = new SmsNotification();
        PushNotification push = new PushNotification();

        email.Send();
        sms.Send();
        push.Send();

        Notification notification = new EmailNotification();
        notification.Send();


        Console.WriteLine("...........Polymorhpism..................");
        Notification first = new EmailNotification();
        Notification second = new SmsNotification();
        Notification third = new PushNotification();

        first.Send();
        second.Send();
        third.Send();

        Notification.SendNotification(new EmailNotification());
        Notification.SendNotification(new SmsNotification());
        Notification.SendNotification(new PushNotification());

//Polymorhpism
        IAnimal animal = new Doggy();
        IAnimal animalSecond = new Cat();

        animal.MakeSound();
        animalSecond.MakeSound();
        animal.Walking();
        animalSecond.Walking();
        animalSecond.ToString();
        Console.WriteLine(animal.ToString());
        Console.WriteLine(animal);
        Console.WriteLine(animalSecond);

    }
}

public class Vehicle
{
    public void Start()
    {
        Console.WriteLine("Vehicle is started");
    }
}

public class Car : Vehicle
{
    public void Start()
    {
        Console.WriteLine("Car is started");
    }
}

public class Motorcycle : Vehicle
{

}

public class Notification
{
    public virtual void Send()
    {
        Console.WriteLine("Sending notification");
    }
    public static void SendNotification(Notification notification)
    {
        notification.Send();
    }
    
}

public class EmailNotification : Notification
{
    public override void Send()
    {
        Console.WriteLine("Sending email");
    }
}

public class SmsNotification : Notification
{
    public override void Send()
    {
        Console.WriteLine("Sending SMS");
    }
}

public class PushNotification : Notification
{
    public override void Send()
    {
        Console.WriteLine("Sending push notification");
    }
}

public interface IAnimal
{
    void MakeSound();
    void Walking();
}

public class Doggy : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Woof");
    }

    public void Walking()
    {
        Console.WriteLine("Dog walks");
    }

    public override string? ToString()
    {
        return "AAAAAAAAAAAA";
    }
}

public class Cat : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Meow");
    }

    public void Walking()
    {
        Console.WriteLine("Cat walks");
    }
}




