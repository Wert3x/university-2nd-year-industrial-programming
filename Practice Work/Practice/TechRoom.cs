public class TechRoom : Room
{
    private string _purpose;

    public string Purpose
    {
        get => _purpose;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Назначение помещения не может быть пустым");
            _purpose = value;
        }
    }

    public TechRoom(int area, int windowsCount, string purpose) : base(area, windowsCount)
    {
        Purpose = purpose;
    }

    public override string ToString()
    {
        return $"Тех. помещение | {base.ToString()}, Назначение: {Purpose}";
    }
}