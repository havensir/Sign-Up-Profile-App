using havensir_M7SignUpProfilePages.Views;

namespace havensir_M7SignUpProfilePages
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
        }
    }
}
