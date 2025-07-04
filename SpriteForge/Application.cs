using SpriteForge.Entities;
using SpriteForge.Entities.BaseType;

namespace SpriteForge;
using Core;

public class Application {
    public static void Main() {
        Player p = new EntityCreator()
            .SetControllable(true)
            .SetName("HERO")
            .Build<Player>();
        
        SpriteForge spriteForge = new SpriteForgeInitializer()
            .Build();
        
        spriteForge.AddEntity(p);
        
        spriteForge.Run();
    }
}
