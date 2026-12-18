using Project26.Models;

namespace Project26.ModelsLogic
{
    internal class Connectivity : ConnectivityModel
    {
        public static Connectivity Instance =>
           IPlatformApplication.Current?.Services.GetService<Connectivity>() ?? new Connectivity();
       
        public Connectivity()
        {
            Microsoft.Maui.Networking.Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
            IsConnected = Microsoft.Maui.Networking.Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
        }

        public override bool IsConnected
        {
            get => _isConnected;
            protected set
            {
                if (_isConnected != value)
                {
                    _isConnected = value;
                   InvokeConnectivityChanged();
                }
            }
        }

        protected override void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
        {
            IsConnected = e.NetworkAccess == NetworkAccess.Internet;
        }
    }
}
