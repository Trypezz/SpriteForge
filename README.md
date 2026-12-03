# SpriteForge – A Game Engine Framework

<img align="right" src="https://visitor-badge.laobi.icu/badge?page_id=Trypezz.SpriteForge&"  />


# Archived
I archived this repo because I don't find the time or motivation to continue this project.


## GameDev – The Way It Should Feel!

SpriteForge is a lightweight 2D game engine for C# that feels like a framework.
It’s a code-first engine built for creativity, not complexity.
With SpriteForge, you can build games in minutes – and learn how they work as you go.
Based on the powerful [Raylib](https://www.raylib.com/) library, SpriteForge simplifies the process of building games, especially for beginners and rapid prototyping.

### Why SpriteForge?
Because at some point, almost every aspiring programmer dreams of making their own video game – and I was no exception!
SpriteForge was born out of my own frustration with the limitations and quirks of standard game libraries: endless `NullPointerExceptions`, `cryptic error messages`, `boilerplate setup code` you always seem to forget, and an overall `clunky workflow` that constantly pulled me out of the creative flow.
Instead of feeling the joy of bringing a game idea to life, I found myself fighting the framework more than actually making a game.

That’s why I created SpriteForge – to remove these barriers and make game development feel approachable and fun again. My goal is to let beginners skip the tedious setup phase and dive straight into what matters most: building worlds, telling stories, and experiencing the magic of game creation without being overwhelmed by technical headaches.

## Take it easy
SpriteForge is designed with ease of use at its core, so even someone completely new to programming can pick it up and start building right away.
Most of the heavy lifting is done behind the scenes: rendering pipelines, asset initialization, object handling etc. – all handled automatically. This means you won’t be tripping over common pitfalls like `NullPointerExceptions` or asking yourself “Did I forget to configure something?”

Thanks to carefully chosen defaults for almost every setting, you can open a project, start typing code, and instantly see your work come to life. No lengthy setup steps, tedious boilerplate (unless you want to), just an immediate path from idea to playable result.

### Not a beginner?
Already know your way around C# game development? Perfect – SpriteForge still has something to offer you!
For experienced developers, it’s a powerful sandbox for rapidly prototyping concepts, testing gameplay mechanics, or crafting smaller-scale projects without getting bogged down in repetitive setup tasks.
By handling the essentials automatically, SpriteForge lets you focus on experimenting with ideas and polishing your vision, instead of constantly managing low-level details. It’s a time-saver, a creative accelerator, and a stress-free way to get ideas onto the screen faster than ever.

## Requirements
- dotnet 9.0 or higher
- A C# IDE (e.g. Visual Studio, Rider, etc.)

## Current Highlight Features
- Easy 2D rendering
- Built-in entity system
- Simple camera controls
- Rapid prototyping support

## Future Plans
- Better collision detecting
  - more precise and customizable shapes
- improved physics
- Sprite handling
- Music/Sound handling
- Proper 3D support

## WIP (Work in Progress)
SpriteForge is a fun project, so it's still expanding.
If there is anything you would like to see in SpriteForge, please let me know!
Please keep in mind that this is a hobby project, and I'm working on it in my free time.
So bugs and missing features are to be expected.

If you have something you think you can help with contact me on [Discord](https://discordapp.com/users/411575050475405312)!

# First things First!
**Play Around!** You can look into the SpriteForge Source Code by holding `Ctrl` and clicking the desired method or class.
If you use an SpriteForge object or creator just press the dot and look what SpriteForge has for you. Almost every method or class has a summary on what it does or how to use it.

## Table of Contents
1. [Getting Started](#getting-started)
2. [Check if SpriteForge is working](#Check-if-SpriteForge-is-working)
3. [Entity System](#entity-system)
   1. [Making Entities Visible](#making-entities-visible)
   2. [Custom Entities](#custom-entities)

---

# Getting Started
- Clone this repo
- Open it in your IDE
- Create a new project within that solution
- right-click your project
- Click 'Add'
- Click 'Reference...'
- Choose 'SpriteForge' (not your project)
- DONE. Now you can just call SpriteForge functions
  
---

### Check if SpriteForge is working
We need to initialize the `Core`.
Just think of it as asking the SpriteForge Core to do something for us. You can put the following code into your `Main.cs` file:

```csharp
using SpriteForge;

public class Application {
    public static void Main() {
        Core sf = new SpriteForgeInitializer()
            .Create();
        
        sf.Run();
    }
}
```

This will start a default SpriteForge environment in 2D. You can move the cam with `W A S D`. If you use the `Mouse Wheel` you can zoom in and out.

#### ⚠️ IMPORTANT: If you want to have back the default values than just remove the options you want to revert in your Creators!

# Entity System
SpriteForge uses an Entity System as a base for any Object. For example the Player. SpriteForge provides an `EntityCreator` that can be used to build a base Entity.
Here is how you use it:

```csharp
Entity player = new EntityCreator()
    .SetName("Hero")
    .SetMaxHp(100)
    //                         X                           Y
    .SetPosition(Configuration.WorldCenterX, Configuration.WorldCenterY )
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

## Custom Entities
So I guess you want to create your own Entities. Maybe an NPC. So let's do that its quite simple.
#### ⚠️ IMPORTANT: Keep in mind that this is a blueprint for all entities. They have to be inside your constructor, no matter if you need or use them! It is to make any type of Entity easier.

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
        int width,
        int height
        base(name, hp, maxHp, isCollidable, isControllable, x, y, width, height) {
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
