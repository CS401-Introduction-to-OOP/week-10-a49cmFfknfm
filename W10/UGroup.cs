using System.Collections;
using System.Collections.Generic;
namespace W10;

public class UGroup : IEnumerable<Unit>
{
    private List<Unit> _members = new List<Unit>();

    public void Add(Unit u) => _members.Add(u);

    public IEnumerator<Unit> GetEnumerator()
    {
        foreach (var u in _members)
            yield return u;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<Unit> GetActiveMembers()
    {
        foreach (var unit in _members)
            if (unit.IsActive)
                yield return unit;
    }

    public IEnumerable<Unit> GetWounded(float threshold)
    {
        foreach (var unit in _members)
            if (unit.Health < threshold)
                yield return unit;
    }
}
