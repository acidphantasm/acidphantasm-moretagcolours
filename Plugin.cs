using BepInEx;
using BepInEx.Unity.IL2CPP;
using MoreTagColours.Config;
using MoreTagColours.Patches;

namespace MoreTagColours
{
    [BepInPlugin("com.acidphantasm.moretagcolours", "acidphantasm-moretagcolours", "1.5.0")]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            MoreTagColoursConfig.InitConfig(Config);
            TagColorPalette.Apply();

            new GetColorPatch().Enable();
            new TagColorsPanelPatch().Enable();
            new ResizeWindowPatch().Enable();
            new SetTagPatch().Enable();
            new SaveTagPatch().Enable();
        }
    }
}
