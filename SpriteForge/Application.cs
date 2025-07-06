using SpriteForge.Entities;
using SpriteForge.Entities.BaseType;

namespace SpriteForge;
using Core;

public class Application {
    public static void Main() {

        EntityCreator.RegisterEntityType<NPC>();
        
        NPC n = new EntityCreator()
            .SetName("NPC")
            .SetPosition(100, 100)
            .Create<NPC>();
        
        Player p = new EntityCreator()
            .SetName("Player")
            .SetHp(100)
            .SetMaxHp(100)
            .SetControllable(true)
            .SetPosition(0, 0)
            .Create<Player>();
        
        SpriteForge spriteForge = new SpriteForgeInitializer()
            .SetGameDimension(GameDimension.ThreeD)
            .Create();
        
        spriteForge.AddEntities(n, p);
        
        spriteForge.Run();
    }
}
