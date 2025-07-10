# SpriteForge – A Game Engine Framework
## GameDev – The Way It Should Feel!

SpriteForge is a lightweight 2D/3D game engine for C# that feels like a framework.
It’s a code-first engine built for creativity, not complexity.
With SpriteForge, you can build games in minutes – and learn how they work as you go.
Based on the powerful [Raylib](https://www.raylib.com/) library, SpriteForge simplifies the process of building games, especially for beginners and rapid prototyping.

### Why SpriteForge?
Because everyone who learns programming wants to make a video game at some point - including me!
SpriteForge was born out of frustration with the standard libraries: constant NullPointerExceptions, always forgetting to set something, unnecessary effort... that took the fun out of it for me.
That's why I created SpriteForge, to take these hurdles away from beginners and let them get straight into the magic of game development.

## Take it easy
SpriteForge is designed to be easy to use, even for beginners.
Because almost everything is handled for you, there's no need to worry about common issues like `NullPointerExceptions`, or things like `Did I forget setting anything up?`.
SpriteForge has default settings for almost everything, so you can just start coding and see the results.

### Not a beginner?
You already know how to make games in C#? Great! SpriteForge is still for you!
Even for the pros out there, SpriteForge can be a great tool to quickly prototype ideas or make small games.

## Requirements
- dotnet 9.0 or higher
- A C# IDE (e.g. Visual Studio, Rider, etc.)


## Future Plans
- Feature to add Sprites
- Feature to use 3D Models (from Blender etc...)
- Feature to implement own music

## WIP (Work in Progress)
SpriteForge is a fun project, so it's still expanding.
If there is anything you would like to see in SpriteForge, please let me know!
Please keep in mind that this is a hobby project, and I'm working on it in my free time.
So bugs and missing features are to be expected.

# First things First!
**Play Around!** You can look into the SpriteForge Source Code by holding `Ctrl` and clicking the desired method or class.
If you use an SpriteForge object or creator just press the dot and look what SpriteForge has for you. Almost every method or class has a summary on what it does or how to use it.

## Table of Contents
1. [Getting Started](#getting-started)
2. [2D and 3D](#2d-and-3d)
   1. [Render Distance](#render-distance)
3. [Entity System](#entity-system)
    1. [Making Entities Visible](#making-entities-visible)

# Getting Started

To see if SpriteForge is working, you can put the following code into your `Main.cs` file:

```csharp
using SpriteForge.Core;

public class Application {
    public static void Main() {
        SpriteForge sf = new SpriteForgeInitializer()
            .Create();
        
        sf.Run();
    }
}
```

This will start a default SpriteForge environment in 2D. You can move the cam with `W A S D`. If you use the `Mouse Wheel` you can zoom in and out.

# 2D and 3D
If you want to make a 3D game just set it in the `SpriteForgeInitializer`, like this:

```csharp
SpriteForge sf = new SpriteForgeInitializer()
    .RenderIn3D(true)
    .Create();

sf.Run();
```

Now SpriteForge will initialize a 3D environment for you. You can move the camera just like in the 2D environment and rotate your view by holding the `Right Mouse Button` and moving the mouse.
If no player entity is present the camera is free and rotates around itself instead of around a fixed point. Use the `Mouse Wheel` to move forward or backward.

## Render Distance
If you think you might need to see further you can easily adjust the `Render Distance`. Be aware that this could lead to performance issues.
This is how you do it:

```csharp
SpriteForge sf = new SpriteForgeInitializer()
    .RenderIn3D(true)
    .SetRenderDistance(7500) // This means you can look 7500 World Units into the distance. 1 World Unit is 64 Pixels by Default.
    .Create();

sf.Run();
```

# Entity System
SpriteForge uses an Entity System as a base for any Object. For example the Player. SpriteForge provides an `EntityCreator` that can be used to build a base Entity.
Here is how you use it:

```csharp
Entity player = new EntityCreator()
    .SetName("Hero")
    .SetMaxHp(100)
    .SetPosition(250, 250) // if you are in a 3D environment use SetPosition(x, y, z);
    .SetControllable(true) // this is to be able to control this entity
    .SetCollidable(true) // For Collision Detection
    .Create<Player>(); // Here you can specify what type of entity you want to create
```

#### ⚠️ IMPORTANT: Always use Entity as the Class otherwise SpriteForge could have problems dealing with your own Entities (We'll get to your own entities later)
#### ⚠️ Do not do this: ⚠️
```csharp
Player player = new EntityCreator()
```

## Making Entities Visible
So now you created a Player Entity but as you may see... It is not visible yet. Let's do this:

```csharp
sf.AddEntity(player); // simple as that
```

or with this you can add multiple Entities at once:

```csharp
sf.AddEntities(player, npc1, npc2...); // etc
```

Now you should see the Player and you can control it. The cam is fixed to the player.

# Custom Entities
So I guess you want to create your own Entities. Maybe an NPC. So let's do that its quite simple.

First you need a Class. In this Example we use the provided NPC class by SpriteForge. It looks like this:

```csharp
public class NPC : Entity {
    public NPC(
        string name,
        int hp,
        int maxHp,
        bool isCollidable,
        bool isControllable,
        int x,
        int y,
        int z,
        int width,
        int height) :
        base(name, hp, maxHp, isCollidable, isControllable, x, y, z, width, height) {
    }
}
```

#### ⚠️ IMPORTANT!!! Your own Entity class need to have the same basic constructor as this NPC class. And it needs to inherit from the base Entity Class.

So if this is set up you can add an `Update()` and `Render()` Method if you need them, like this:

```csharp
// deltaTime is important so your game does run at the same speed with every FPS Setting.
public override void Update(float deltaTime) { // Important: Override the base method from Entity
        // NPC-specific update logic can be added here
        base.Update(deltaTime); // Here we just using the base Update
    }
    
    public override void Render() { // Important: Override the base method from Entity
        // NPC-specific render logic can be added here
        base.Render(); // Here we just using the base Render
    }
```

After that you are ready to go. You need to go to your Main Class and register your Entity in the EntityCreator.
We do that like this:

```csharp
// It's a static method so we can call the registration from the class directly
EntityCreator.RegisterEntityType<NPC>(); // Here where <NPC> is in you can enter your own Entity Class.
```

Now you can create your own Entities with the SpriteForge EntityCreator.
If you try to create an Entity that is not registered you'll get a Warning from SpriteForge, but your Entity will be a `DefaultEntity` and it's rendered in red for you to identify the Entity in the environment.