using SpriteForge.Entities;

namespace SpriteForge;
using Core;

public class Application {
    public static void Main() {
        Player player = new Player("Hero",
            100, 100, true,
            true, 100, 100, 50, 50);
        
        SpriteForge spriteForge = new SpriteForgeInitializer()
            .SetTitle("JUSTIN IS DOOF")
            .Build();
        
        spriteForge.AddEntity(player);
        
        spriteForge.Run();
    }
}
