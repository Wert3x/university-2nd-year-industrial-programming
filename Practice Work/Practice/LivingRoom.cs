public class LivingRoom : Room
{
    public  bool HasSleepingPlaces{get; set;}

    public LivingRoom(int area, int windowsQuantity, bool hasSleepingPlaces) : base(area, windowsQuantity)
    {
        HasSleepingPlaces = hasSleepingPlaces;
    }

    public override string ToString()
    {
        string sleeping = HasSleepingPlaces ? "есть" : "нет";

        return $"Жилая комната | {base.ToString()}, Спальные места: {sleeping}";
    }
}