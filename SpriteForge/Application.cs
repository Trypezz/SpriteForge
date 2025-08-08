using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Entities;
using SpriteForge.Entities.BaseType;

namespace SpriteForge;
using Core;

public class Application {
    public static void Main() {
        SpriteForge spriteForge = new SpriteForgeInitializer()
            .RenderIn3D(false)
            .Create();
        
        EntityCreator.RegisterEntityType<NPC>();

        Entity p1 = new EntityCreator()
            .SetName("Player")
            .SetControllable(true)
            .SetPosition(Configuration.WorldCenterX - 250, 1000, 0)
            .SetMass(100f)
            .SetCollidable(true)
            .Create<Player>();
        
        Entity p2 = new EntityCreator()
            .SetName("NPC")
            .SetMass(10f)
            .SetPosition(Configuration.WorldCenterX - 150, 1000, 0)
            .SetCollidable(true)
            .Create<NPC>();
        
        Entity p3 = new EntityCreator()
            .SetName("Enemy")
            .SetPosition(Configuration.WorldCenterX - 50, 1000, 0)
            .SetMass(50f)
            .SetCollidable(true)
            .Create<Enemy>();
        
        p2.Color = Color.Purple;
        p3.Color = Color.Yellow;
        
        spriteForge.AddEntities(p1, p2, p3);
        
        spriteForge.Run();
    }
}
