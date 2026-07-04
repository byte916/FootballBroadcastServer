namespace FootballBroadcastServer.Classes
{
    public class TournamentUpdateNotifier
    {
        private TaskCompletionSource<string> _tcs =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        private string _version = Guid.NewGuid().ToString();

        public string CurrentVersion => _version;

        public Task<string> WaitForUpdateAsync(string currentVersion, CancellationToken ct)
        {
            // Если версия уже изменилась — сразу возвращаем
            if (_version != currentVersion)
                return Task.FromResult(_version);

            return _tcs.Task.WaitAsync(ct);
        }

        public void NotifyUpdate()
        {
            _version = Guid.NewGuid().ToString();

            var old = Interlocked.Exchange(
                ref _tcs,
                new(TaskCreationOptions.RunContinuationsAsynchronously));

            old.TrySetResult(_version);
        }
    }
}
