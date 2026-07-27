using System.Collections.Concurrent;

namespace TopicRegistrationService.Service
{
    public static class UserPresenceTracker
    {
        private static readonly ConcurrentDictionary<int, DateTime> LastSeen = new();
        private static readonly TimeSpan OnlineWindow = TimeSpan.FromSeconds(75);

        public static void MarkOnline(int userId)
        {
            LastSeen[userId] = DateTime.UtcNow;
        }

        public static void MarkOffline(int userId)
        {
            LastSeen.TryRemove(userId, out _);
        }

        public static bool IsOnline(int userId)
        {
            return LastSeen.TryGetValue(userId, out var lastSeen)
                && DateTime.UtcNow - lastSeen <= OnlineWindow;
        }

        public static DateTime? GetLastSeen(int userId)
        {
            return LastSeen.TryGetValue(userId, out var lastSeen)
                ? lastSeen
                : null;
        }
    }
}
