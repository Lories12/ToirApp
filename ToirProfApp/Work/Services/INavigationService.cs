namespace Work.Services;

public interface INavigationService
{
    event EventHandler<NavigationEventArgs>? PageChanged;
    void Navigate<TPage>();
    void Navigate(Type pageType);
}

public sealed class NavigationEventArgs : EventArgs
{
    public NavigationEventArgs(Type pageType) => PageType = pageType;
    public Type PageType { get; }
}
