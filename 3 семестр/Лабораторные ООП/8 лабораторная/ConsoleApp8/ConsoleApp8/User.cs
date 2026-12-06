using System;

public delegate void MoveHandler(double move); 
public delegate void CompressHandler(double compress);

public class User
{
    public string Name { get; set; }

    public User(string name)
    {
        Name = name;
    }

    public event MoveHandler Move;
    public event CompressHandler Compress;

    public void OnMove(double offset)
    {
        Console.WriteLine($"\nВызывается событие перемещения на {offset}");
        Move?.Invoke(offset);
    }

    public void OnCompress(double factor)
    {
        Console.WriteLine($"\nВызывается событие сжатия с коэффициентом {factor}");
        Compress?.Invoke(factor);
    }
}