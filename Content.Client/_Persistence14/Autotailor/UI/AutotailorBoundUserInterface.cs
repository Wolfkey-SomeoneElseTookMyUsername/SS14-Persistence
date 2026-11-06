using Content.Client.Lathe.UI;
using JetBrains.Annotations;
using Robust.Client.UserInterface;

namespace Content.Client._Persistence14.Autotailor.UI;

[UsedImplicitly]
public sealed class AutotailorBoundUserInterface : BoundUserInterface
{
    private AutotailorMenu? _menu;
    public AutotailorBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }
    protected override void Open()
    {
        base.Open();

        _menu = this.CreateWindowCenteredRight<AutotailorMenu>();
        //_menu.SetEntity(Owner);
    }
}
