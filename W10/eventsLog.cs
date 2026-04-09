using System.Collections;
using System.Collections.Generic;
namespace W10;

public class eventsLog : IEnumerable<Event>
{
    private List<Event> _actions = new List<Event>();

    public void Add(Event a) => _actions.Add(a);

    public IEnumerator<Event> GetEnumerator()
    {
        foreach (var a in _actions)
            yield return a;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<Event> GetByType(string type)
    {
        foreach (var a in _actions)
            if (a.eventType == type)
                yield return a;
    }
}
