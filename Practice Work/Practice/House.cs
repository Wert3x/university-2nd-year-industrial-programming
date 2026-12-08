using System.Collections.Generic;
using System.Linq;
using System.Text;

public class House
{
    
    private List<Room> _rooms = new List<Room>();

    public void Add(Room room)
    {
        if (room != null) _rooms.Add(room);
    }

    public int Area
    {
        get
        {
            return _rooms.OfType<LivingRoom>().Sum(r => r.Area);
        }
    }

    public bool IsTechRoom()
    {
        return _rooms.Any(r => r is TechRoom);
    }

    public void SortRooms()
    {
        _rooms.Sort();
    }

    public IEnumerable<Room> GetRooms() => _rooms;

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("=== ИНФОРМАЦИЯ О ДОМЕ ===");

        foreach (var room in _rooms)
        {
            sb.AppendLine(room.ToString());
        }

        sb.AppendLine($"------------------------------");
        sb.AppendLine($"Общая площадь жилых помещений: {Area} кв. м.");

        return sb.ToString();
    }
}