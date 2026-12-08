using System;

public abstract class Room : IComparable<Room>
{

    private int _area;
    private int _windowsQuantity;

    public int Area
    {
        get => _area;
        set
        {
            if (value <= 0) throw new ArgumentException("Площадь должна быть больше 0.");

            _area = value;

        }
    }    

    public int WindowsQuantity
    {
        get => _windowsQuantity;
        set
        {
            if (value < 0) throw new ArgumentException("Окон не может быть меньше 0.");

            _windowsQuantity = value;
        }
    }

    protected Room(int area, int windowsQuantity)
    {
        Area = area;
        WindowsQuantity = windowsQuantity;
    }

    public int CompareTo(Room? other) 
    {
        if (other == null) return 1;
        return this.Area.CompareTo(other.Area);
    }

    public override string ToString()
    {
        return $"Площадь {Area} кв. м., окон: {WindowsQuantity}";
    }
}