using SpriteForge.Config;
using SpriteForge.Entities;
using SpriteForge.Entities.BaseType;

namespace SpriteForge;
using Core;

public class Application {
    public static void Main() {

        EntityCreator.RegisterEntityType<NPC>();
        
        NPC n = new EntityCreator()
            .SetName("NPC")
            .SetPosition(250, 0)
            .Create<NPC>();
        
        Player p = new EntityCreator()
            .SetName("Player")
            .SetHp(100)
            .SetMaxHp(100)
            .SetControllable(true)
            .SetPosition(Configuration.WorldCenterX - 50, 0)
            .Create<Player>();
        
        SpriteForge spriteForge = new SpriteForgeInitializer()
            .RenderIn3D(true)
            .Create();
        
        spriteForge.AddEntities(n, p);
        
        spriteForge.Run();
    }
}
