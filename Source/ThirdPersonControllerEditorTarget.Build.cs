using Flax.Build;

public class ThirdPersonControllerEditorTarget : GameProjectEditorTarget
{
    /// <inheritdoc />
    public override void Init()
    {
        base.Init();

        // Reference the modules for editor
        Modules.Add("ThirdPersonController");
        Modules.Add("ThirdPersonControllerEditor");
    }
}
