using System.Windows;

namespace Work.Infrastructure;

public static class AsyncLoader
{
    public static async Task RunAsync(Func<Task> action, Action<Exception>? onError)
    {
        try
        {
            await action();
        }
        catch (Exception exception)
        {
            onError?.Invoke(exception);
        }
    }
}
