public class MusicalInstrument
{
    protected string _name;
    protected string _sound;
    protected string _description;
    protected string _history;

    public MusicalInstrument(string name, string sound, string description, string history)
    {
        _name = name;
        _sound = sound;
        _description = description;
        _history = history;
    }

    public virtual void Sound()
    {
        Console.WriteLine($"Sound: {_sound}");
    }

    public virtual void Show()
    {
        Console.WriteLine($"Instrument: {_name}");
    }

    public virtual void Description()
    {
        Console.WriteLine($"Description: {_description}");
    }

    public virtual void History()
    {
        Console.WriteLine($"History: {_history}");
    }
    
}


public class Violin : MusicalInstrument
{
    public Violin() : base(
        "Violin",
        "Violing is playing",
        "Xis simebiani sakravi",
        "sakmaod soliduri sakravi dzirdzveli droidan")
    {
        
    }
}

public class Ukulele : MusicalInstrument
{
    public Ukulele() : base(
        "Ukulele",
        "Ukulele is playing",
        "patara gitaris msgavsi",
        "portugaliuri sakravi")
    {
        
    }
}

public class Trombone : MusicalInstrument
{
    public Trombone() : base(
        "Trombone",
        "Trombone is playing",
        "a large sliding tube",
        "me-15 saukunis sakravi"){}
}

public class Cello : MusicalInstrument
{
    public Cello() : base(
        "Cello",
        "Cello is playing",
        "Cello dzaan magari sakravi",
        "me-16 saukunis sakravi"){}
}


public abstract class Worker
{
    public abstract void Print();
}

public class President : Worker
{
    public override void Print()
    {
        Console.WriteLine("sakartvelos pirveli prezidenti - zviad gamsaxurdia");
    }
}

public class Security : Worker
{
    public override void Print()
    {
        Console.WriteLine("tkvens kompanias icavs SHPS Algani");
    }
}


public class Manager : Worker
{
    public override void Print()
    {
        Console.WriteLine("Managerebi yvelaze did shromas deben");
    }
}

public class Engineer : Worker
{
    public override void Print()
    {
        Console.WriteLine("manager avalebs engineer s davalebebs.");
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Task 1:");
        
        Violin myviolin = new Violin();
        myviolin.Sound();
        myviolin.Show();
        myviolin.Description();
        myviolin.History();

        Console.WriteLine("-------------------");

        Console.WriteLine("Task 2:");

        Worker[] workers = new Worker[]
        {
            new President(),
            new Security(),
            new Manager(),
            new Engineer()
        };

        foreach (var worker in workers)
        {
            worker.Print();
            Console.WriteLine();
        }


    }
}