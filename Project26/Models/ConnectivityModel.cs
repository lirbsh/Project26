namespace Project26.Models
{
    internal abstract class ConnectivityModel
    {
        protected bool _isConnected;
        protected abstract void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e);

        public abstract bool IsConnected { get; protected set; }

        public event EventHandler? ConnectivityChanged;
        protected void InvokeConnectivityChanged() => ConnectivityChanged?.Invoke(this, EventArgs.Empty);
    }
}
