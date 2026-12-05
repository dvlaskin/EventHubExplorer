using Domain.Models;

namespace WebUI.Components.Shared;

/// <summary>A received message and its display number within the current list.</summary>
public sealed record ReceivedMessageEntry(long Number, IncomingMessage Message);
