using System;
using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class DebugRenderBounds : IEcsInitSystem, IEcsRunSystem
{
    private EcsWorld _world;
    private EcsPool<GameObject> pool;
    private EcsFilter filter;
    private SpriteBatch _spriteBatch;
    private Texture2D _pixelTexture;  // 1x1 пиксель для рисования линий

    public DebugRenderBounds(EcsWorld world, SpriteBatch spriteBatch)
    {
        _world = world;
        _spriteBatch = spriteBatch;
    }

    public void Init(IEcsSystems systems)
    {
        pool = _world.GetPool<GameObject>();
        filter = _world.Filter<GameObject>().End();
        
        // Создаём 1x1 текстуру (белый пиксель) для линий
        _pixelTexture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
        _pixelTexture.SetData(new[] { Color.White });
    }

    public void Run(IEcsSystems systems)
    {
        filter = _world.Filter<GameObject>().End();
        foreach (int entity in filter)
        {
            var gameObject = pool.Get(entity);
            if (!gameObject.Active) continue;

            ref Bounds bounds = ref _world.GetPool<Bounds>().Get(entity);
            ref ColorComponent color = ref _world.GetPool<ColorComponent>().Get(entity);
            
            // Получаем Rectangle из Bounds (предполагаю, что Bounds имеет Rectangle)
            Rectangle rect = bounds.Rectangle;
            
            // Рисуем контур: четыре линии
            float lineThickness = 1f;  // Толщина линии (можно увеличить для видимости)
            
            // Верхняя линия
            _spriteBatch.Draw(_pixelTexture, new Rectangle(rect.X, rect.Y, rect.Width, (int)lineThickness), color.Value);
            // Нижняя линия
            _spriteBatch.Draw(_pixelTexture, new Rectangle(rect.X, rect.Bottom - (int)lineThickness, rect.Width, (int)lineThickness), color.Value);
            // Левая линия
            _spriteBatch.Draw(_pixelTexture, new Rectangle(rect.X, rect.Y, (int)lineThickness, rect.Height), color.Value);
            // Правая линия
            _spriteBatch.Draw(_pixelTexture, new Rectangle(rect.Right - (int)lineThickness, rect.Y, (int)lineThickness, rect.Height), color.Value);
        }
    }
}
