using SpriteForge.Config;
using SpriteForge.Entities;
using SpriteForge.Entities.BaseType;

namespace SpriteForge;
using Core;

public class Application {
    public static void Main() {
        SpriteForge spriteForge = new SpriteForgeInitializer()
            .RenderIn3D(true)
            .SetFullscreen(false)
            .Create();
        /*
        EntityCreator.RegisterEntityType<NPC>();
        
        Entity n = new EntityCreator()
            .SetName("NPC")
            .Create<NPC>();
        
        Entity p = new EntityCreator()
            .SetName("Player")
            .SetHp(100)
            .SetMaxHp(100)
            .SetPosition(Configuration.WorldCenterX + 100, 0, 0)
            .SetControllable(true)
            .Create<Player>();
        
        spriteForge.AddEntities(n, p);
        */
        spriteForge.Run();
    }
}
