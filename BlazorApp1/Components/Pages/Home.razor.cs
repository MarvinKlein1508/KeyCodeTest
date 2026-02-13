using Microsoft.FluentUI.AspNetCore.Components;

namespace BlazorApp1.Components.Pages;

public partial class Home : IKeyCodeListener, IAsyncDisposable
{
    protected override void OnInitialized()
    {
        keyCodeService.RegisterListener(this);
    }


    public async Task OnKeyUpAsync(FluentKeyCodeEventArgs args)
    {
        
    }

    public ValueTask DisposeAsync()
    {
        keyCodeService.UnregisterListener(this);
        return ValueTask.CompletedTask;
    }

    public async Task OnKeyDownAsync(FluentKeyCodeEventArgs args)
    {
        if (args.CtrlKey && args.Key is KeyCode.KeyF)
        {
            await dialogService.ShowInfoAsync("You have pressed CTRL+F", "Success");
        }
    }
}