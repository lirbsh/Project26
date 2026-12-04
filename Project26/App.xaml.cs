using Project26.Views;

namespace Project26
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            //return new Window(new AppShell());
           return new Window(new AuthPage());
        }
    }
}