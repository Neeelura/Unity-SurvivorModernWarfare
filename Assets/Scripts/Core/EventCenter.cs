using System;
using System.Collections.Generic;

public static class GameEvents
{
    public const string EnemyDied = nameof(EnemyDied);
    public const string WeaponSelectionRequested = nameof(WeaponSelectionRequested);
}

/// <summary>
/// 跨系统全局事件中心
/// </summary>
public static class EventCenter
{
    private static readonly Dictionary<string, Action> eventTable =
        new Dictionary<string, Action>();

    public static void AddListener(string eventType, Action handler)
    {
        if (eventTable.TryGetValue(eventType, out Action listeners))
            eventTable[eventType] = listeners + handler;
        else
            eventTable[eventType] = handler;
    }

    public static void Broadcast(string eventType)
    {
        if (eventTable.TryGetValue(eventType, out Action listeners))
            listeners?.Invoke();
    }

    public static void RemoveListener(string eventType, Action handler)
    {
        if (!eventTable.TryGetValue(eventType, out Action listeners))
            return;

        listeners -= handler;
        if (listeners == null)
            eventTable.Remove(eventType);
        else
            eventTable[eventType] = listeners;
    }
}
