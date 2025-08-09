using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Entities;
using SpriteForge.Entities.BaseType;

namespace SpriteForge;
using Core;

public class Application {
    public static void Main() {
        SpriteForge spriteForge = new SpriteForgeInitializer()
            .RenderIn3D(true)
            .SetGravity(7)
            .Create();

        Entity player = new EntityCreator()
            .SetName("Player")
            .SetControllable(true)
            .Create<Player>();
        
        spriteForge.AddEntities(player);
        
        spriteForge.Run();
    }
}
