using Domain.Helpers;
using Domain.Models;

namespace WebUI.Components.Shared;

internal sealed class ReceivedMessageStream
{
    private readonly CircularBuffer<ReceivedMessageEntry> messages = new(50);
    private long nextNumber = 1;

    public IEnumerable<ReceivedMessageEntry> Messages => messages;
    public ReceivedMessageEntry? Latest { get; private set; }
    public ReceivedMessageEntry? Displayed { get; private set; }

    public void Add(IncomingMessage message)
    {
        var entry = new ReceivedMessageEntry(nextNumber++, message);
        messages.Add(entry);
        Latest = Displayed = entry;
    }

    public void Display(ReceivedMessageEntry entry)
    {
        if (messages.Any(current => ReferenceEquals(current, entry)))
            Displayed = entry;
    }

    public void Clear()
    {
        messages.Clear();
        Latest = Displayed = null;
        nextNumber = 1;
    }
}
