using Content.Shared._Persistence14.Autotailor;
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
        _menu.SetEntity(Owner);
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);

        switch (state)
        {
            case AutotailorUpdateState msg:
                if (_menu != null)
                    _menu.ClothingTypes = msg.ClothingTypes;
                _menu?.PopulateRecipes();
                break;
        }
    }
}
