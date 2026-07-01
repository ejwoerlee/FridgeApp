namespace FridgeApp.Services;

public class ShellNavigationService : INavigationService
{
    public Task GoToAsync(string route)
    {
        return Shell.Current?.GoToAsync(route) ?? Task.CompletedTask;
    }

    public Task GoBackAsync()
    {
        return Shell.Current?.GoToAsync("..") ?? Task.CompletedTask;
    }
}
