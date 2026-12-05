using Microsoft.Maui.Controls;
namespace ShablonMaui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }
        private void OnLightThemeClicked(object sender, EventArgs e)
        {
            LightButton.Opacity = 1.0;   // активная — полностью видна
            DarkButton.Opacity = 0.4;    // неактивная — приглушена
            if (Application.Current != null)
                Microsoft.Maui.Controls.Application.Current.UserAppTheme = AppTheme.Light;
        }

        private void OnDarkThemeClicked(object sender, EventArgs e)
        {
            LightButton.Opacity = 0.4;
            DarkButton.Opacity = 1.0;
            if (Application.Current != null)
                Microsoft.Maui.Controls.Application.Current.UserAppTheme = AppTheme.Dark;
        }
    }
}
