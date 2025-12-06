using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Leopotam.EcsLite;
using System.Collections.Generic;
using System;
namespace RTS;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private EcsWorld _world;
    private EcsSystems _updateSystems;
    private EcsSystems _fixedSystems;
    private EcsSystems _drawSystems;
    private EcsSystems _uiSystems;
    
    private Camera _camera;

    static public float DeltaTime;
    static public Vector2 MouseGlobalPosition;
    static public MouseState CurrentMouseState;
    static public MouseState PreviousMouseState;

    public static Grid WorldGrid;
    public static int Xmap = 1000;
    public static int Ymap = 1000;
    static public int XLLimit = -Xmap;
    static public int XRLimit = Xmap;
    static public int YLLimit = -Ymap;
    static public int YRLimit = Ymap;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.SynchronizeWithVerticalRetrace = false;  // Отключаем VSync

        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1 / 300.0);
        _graphics.PreferredBackBufferWidth = 800;
        _graphics.PreferredBackBufferHeight = 600;
        _graphics.ApplyChanges();




        _world = new EcsWorld();
        _updateSystems = new EcsSystems(_world);
        _fixedSystems = new EcsSystems(_world);
        _drawSystems = new EcsSystems(_world);
        _uiSystems = new EcsSystems(_world);

        WorldGrid = new Grid(25, Xmap*2, Ymap*2);

        _camera = new Camera(GraphicsDevice.Viewport, GraphicsDevice);
        _camera.Init();

        var selectionInputSystem = new SelectionInputSystem(_world, _camera);
        _updateSystems
        .Add(new PlayerInitSystem(_world, GraphicsDevice))
        //.Add(new PlayerMovement(_world))
        //.Add(new MouseClickSystem(_world))
        .Add(new ObjectInitSystem(_world, GraphicsDevice, _spriteBatch))
        .Add(selectionInputSystem)
        .Add(new SelectionDetectSystem(_world, selectionInputSystem))

        .Add(new MoveToSystem(_world, _camera))
        .Add(new UnitMovement(_world))
        // .Add(new WallInit(_world, GraphicsDevice))
        .Init();

        



        base.Initialize();
    }

    private SpriteFont _font;
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        
        _font = Content.Load<SpriteFont>("Fonts/Arial");
        // Console.WriteLine(_font == null);
        _drawSystems
        .Add(new TestObjectRenderSystem(_world, GraphicsDevice, _spriteBatch))
        .Add(new ObjectRenderSystem(_world, _spriteBatch))
        .Add(new SelectionRenderSystem(_world, GraphicsDevice, _spriteBatch, _camera))

        //Debug
        // .Add(new DebugRenderBounds(_world, _spriteBatch))
        .Add(new DebugMapView(_world, _spriteBatch, _camera))
        .Add(new GridRenderSystem(_spriteBatch, GraphicsDevice,_camera))
        .Init();

        _uiSystems
        .Add(new FpsSystem(_spriteBatch, _font))
        .Init();
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        CurrentMouseState = Mouse.GetState();
        Vector2 mousePosition = new Vector2(CurrentMouseState.X, CurrentMouseState.Y);

        MouseGlobalPosition = Vector2.Transform(mousePosition, Matrix.Invert(_camera.GetTransformMatrix()));

        DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _updateSystems.Run();

        _camera.Update(DeltaTime);  // Добавлено: обновляем камеру
        
        PreviousMouseState = CurrentMouseState;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin(transformMatrix: _camera.GetTransformMatrix());
        _drawSystems.Run();
        _spriteBatch.End();

        _spriteBatch.Begin();
        _uiSystems.Run();
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
