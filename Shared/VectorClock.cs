namespace Shared;

public class VectorClock
{
    public string NodeId { get; }
    public Dictionary<string, int> Clock { get; private set; }
    private Stack<Dictionary<string, int>> history = new();

    public VectorClock(string nodeId)
    {
        NodeId = nodeId;
        Clock = new() { [NodeId] = 0 };
    }

    public void Increment()
    {
        Clock[NodeId]++;
    }

    public void Merge(Dictionary<string, int> incoming)
    {
        foreach (var kvp in incoming)
            Clock[kvp.Key] = Math.Max(Clock.GetValueOrDefault(kvp.Key, 0), kvp.Value);
    }

    public void SaveState()
    {
        history.Push(Clock.ToDictionary(e => e.Key, e => e.Value));
    }

    public void Rollback()
    {
        if (history.Count > 0)
        {
            Clock = history.Pop();
            Console.WriteLine($"[{NodeId}] ⚠️ ROLLBACK performed. Clock restored to: {string.Join(", ", Clock.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}");
        }
        else
        {
            Console.WriteLine($"[{NodeId}] ⚠️ ROLLBACK attempted but no history available.");
        }
    }

    public void RestoreClock(Dictionary<string, int> previousState)
    {
        if (previousState == null)
            throw new ArgumentNullException(nameof(previousState));
        
        Clock = previousState.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        Console.WriteLine($"[{NodeId}] ⚠️ CLOCK RESTORED to: {string.Join(", ", Clock.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}");
    }

    public Dictionary<string, int> GetClockCopy() =>
        Clock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
}