using Coworkee.Client.Blazor.Components.Groups;
using Coworkee.Client.Blazor.Navigation;
using Nextended.Core.Attributes;

namespace MyApp.Web.Client.Navigation;

/// <summary>The group picker in the app bar.</summary>
[RegisterAs(typeof(IAppBarContributor), ServiceLifetime = ServiceLifetime.Singleton)]
internal sealed class MyAppAppBar : IAppBarContributor
{
    public IEnumerable<AppBarItem> Items => [new(typeof(GroupScopePicker), Title: "Groups")];
}
