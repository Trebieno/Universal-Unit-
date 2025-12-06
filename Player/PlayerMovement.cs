using System;
using System.IO;
using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

class PlayerMovement : IEcsInitSystem, IEcsRunSystem
{
    private EcsWorld _world;
    private EcsPool<GameObject> pool;
    private EcsFilter filter;
    private EcsFilter filterWall;
    private KeyboardState _previousKeyboardState;

    public PlayerMovement(EcsWorld world)
    {
        _world = world;
        
    }

    public void Init(IEcsSystems systems)
    {
        pool = _world.GetPool<GameObject>();
        filter = _world.Filter<Player>().Inc<Movement>().End();
        filterWall = _world.Filter<Wall>().End();
        _previousKeyboardState = Keyboard.GetState();
    }

    public void Run(IEcsSystems systems)
    {
        KeyboardState currentKeyboardState = Keyboard.GetState();

        Vector2 direction = Vector2.Zero;
        direction.X += currentKeyboardState.IsKeyDown(Keys.D) ? 1f : 0f;  // Вправо
        direction.X -= currentKeyboardState.IsKeyDown(Keys.A) ? 1f : 0f;  // Влево
        direction.Y -= currentKeyboardState.IsKeyDown(Keys.W) ? 1f : 0f;  // Вверх
        direction.Y += currentKeyboardState.IsKeyDown(Keys.S) ? 1f : 0f;  // Вниз
        foreach (var entity in filter)
        {
            Vector2 newPos = pool.Get(entity).Position + direction * _world.GetPool<Movement>().Get(entity).Speed;

            pool.Get(entity).Position = newPos;
        }

        _previousKeyboardState = currentKeyboardState;
    }
}