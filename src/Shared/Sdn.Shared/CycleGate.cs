namespace Sdn.Shared;

public class CycleGate
{
    private readonly HashSet<string> _requiredInputs;
    private readonly Dictionary<long, Dictionary<string, object>> _partial = new();
    private readonly object _lock = new();

    private long? _highestCycleSeen;
    private long? _highestCompletedCycle;

    public CycleGate(IEnumerable<string> requiredInputs)
    {
        _requiredInputs = new HashSet<string>(requiredInputs);
    }

    public IReadOnlyDictionary<string, object>? TryAdd(long cycleId, string inputName, object payload, int graceCycles = 1)
    {
        lock (_lock)
        {
            if (_highestCompletedCycle.HasValue && cycleId < _highestCompletedCycle.Value)
            {
                Console.WriteLine($"[cycle] відкинуто застарілий вхід '{inputName}' для cycleId={cycleId} (вже завершено {_highestCompletedCycle})");
                return null;
            }

            if (_highestCycleSeen.HasValue && cycleId < _highestCycleSeen.Value - graceCycles)
            {
                Console.WriteLine($"[cycle] відкинуто застарілий вхід '{inputName}' для cycleId={cycleId} (найновіший {_highestCycleSeen})");
                return null;
            }

            _highestCycleSeen = _highestCycleSeen.HasValue ? Math.Max(_highestCycleSeen.Value, cycleId) : cycleId;

            if (!_partial.TryGetValue(cycleId, out var slot))
            {
                slot = new Dictionary<string, object>();
                _partial[cycleId] = slot;
            }

            slot[inputName] = payload;

            if (!_requiredInputs.All(slot.ContainsKey))
            {
                return null;
            }

            _highestCompletedCycle = _highestCompletedCycle.HasValue ? Math.Max(_highestCompletedCycle.Value, cycleId) : cycleId;

            foreach (var oldCycle in _partial.Keys.Where(c => c <= cycleId).ToList())
            {
                _partial.Remove(oldCycle);
            }

            return slot;
        }
    }
}
