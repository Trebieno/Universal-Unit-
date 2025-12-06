using System;
using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class ObjectRenderSystem : IEcsInitSystem, IEcsRunSystem
{
    private EcsWorld _world;
    private EcsPool<GameObject> pool;
    private EcsFilter filter;
    private SpriteBatch _spriteBatch;
    public ObjectRenderSystem(EcsWorld world, SpriteBatch spriteBatch)
    {
        _world = world;
        _spriteBatch = spriteBatch;
    }


    public void Init(IEcsSystems systems)
    {
        pool = _world.GetPool<GameObject>();
        filter = _world.Filter<GameObject>().End();
    }

    public void Run(IEcsSystems systems)
    {
        filter = _world.Filter<GameObject>().End();
        foreach (int entity in filter)
        {
            var gameObject = pool.Get(entity);

            ref Bounds bounds = ref _world.GetPool<Bounds>().Get(entity);
            ref ColorComponent color = ref _world.GetPool<ColorComponent>().Get(entity);
            
            if(!gameObject.Active)continue;
            // Рисуем текстуру круга с центром в gameObject.position
            _spriteBatch.Draw(
                gameObject.Texture,          // Текстура
                gameObject.Position,         // Позиция (центр круга)
                null,                        // Source rectangle (null — вся текстура)
                color.Value,                 // Цвет (белый)
                gameObject.Rotation,                          // Поворот (0 градусов)
                new Vector2(gameObject.Texture.Width / 2f, gameObject.Texture.Height / 2f),  // Origin (центр текстуры)
                gameObject.Scale,                          // Масштаб (1x)
                SpriteEffects.None,          // Эффекты (нет)
                0f                           // Layer depth (0 — передний план)
            );
        }
    }
}