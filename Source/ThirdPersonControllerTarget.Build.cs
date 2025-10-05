using Flax.Build;

public class ThirdPersonControllerTarget : GameProjectTarget
{
    /// <inheritdoc />
    public override void Init()
    {
        base.Init();

        // Reference the modules for game
        Modules.Add("ThirdPersonController");
    }
}
