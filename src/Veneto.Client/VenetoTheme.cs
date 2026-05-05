using MudBlazor;
using Veneto.Client;

namespace Veneto.Client;

public class PaletteVenetto : MudBlazor.Palette
{
    public PaletteVenetto()
    {
        Primary = "#e30613";// Rojo Veneto
        Secondary = "#f7b733"; // Amarillo Veneto
        Tertiary = "#f5f5f5"; // Fondo claro
        Background = "#fffdfa"; // Fondo general
        AppbarBackground = "#e30613"; // AppBar rojo
        AppbarText = "#fffdfa";
        DrawerBackground = "#fffdfa";
        DrawerText = "#e30613";
        Surface = "#fffdfa";
        Success = "#43a047";
        Info = "#1976d2";
        Warning = "#ffa000";
        Error = "#d32f2f";
        TextPrimary = "#222";
        TextSecondary = "#e30613";
        ActionDefault = "#e30613";
        ActionDisabled = "#f5f5f5";
        ActionDisabledBackground = "#f7b733";
    }
}

