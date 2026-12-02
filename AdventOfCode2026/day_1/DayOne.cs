namespace AdventOfCode2026.day_1;

public class DayOne
{
    private List<DayOneEntry> _entries = new List<DayOneEntry>();


    public void getMostCommonMultiplied()
    {
        
        List<int> rawData = Input.Data;

        foreach (int id in rawData)
        {
            if (_entries.Exists(e => e.id == id))
            {
                _entries.Find(e => e.id == id).count++;
                Console.WriteLine("Found existing entry with id: " + id + " and count: " + _entries.Find(e => e.id == id).count + "");
            } else {
                _entries.Add(new DayOneEntry(id, 1));
                Console.WriteLine("Added new entry with id: " + id + " and count: " + 1 + "");
            }
        }
        
        
        // least
        _entries.Sort((a, b) => a.count.CompareTo(b.count));
        
        // most
        // _entries.Sort((a, b) => b.count.CompareTo(a.count));
        
        Console.WriteLine("Sorted entries: " + _entries.Count);
        
        List<DayOneEntry> topEntries = _entries.GetRange(0, 3);
        
        Console.WriteLine("Top entry 1: " + topEntries[0].id + " with count: " + topEntries[0].count);
        Console.WriteLine("Top entry 2: " + topEntries[1].id + " with count: " + topEntries[1].count);
        Console.WriteLine("Top entry 3: " + topEntries[2].id + " with count: " + topEntries[2].count);
        
        int result = topEntries[0].id * topEntries[1].id * topEntries[2].id;

        Console.WriteLine("Result: " + result);
    }
}