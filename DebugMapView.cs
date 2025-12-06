using System;
using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RTS;

public class DebugMapView : IEcsInitSystem, IEcsRunSystem
{
    private EcsWorld _world;
    private EcsPool<GameObject> pool;
    private EcsFilter filter;
    private SpriteBatch _spriteBatch;
    private Texture2D _pixelTexture;  // 1x1 пиксель для рисования линий
    private Camera _camera;
    public DebugMapView(EcsWorld world, SpriteBatch spriteBatch, Camera camera)
    {
        _world = world;
        _spriteBatch = spriteBatch;
        _camera = camera;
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
        // Получаем границы карты из статических полей
        float xLeft = Game1.XLLimit;
        float xRight = Game1.XRLimit;
        float yTop = Game1.YLLimit;  // YLLimit - верхняя граница (минимум Y)
        float yBottom = Game1.YRLimit;  // YRLimit - нижняя граница (максимум Y)
        
        // Толщина линии контура (можно увеличить для видимости)
        float lineThickness = (int)MathHelper.Clamp((int)(3 / _camera.Zoom), 3, 10f);;
        
        // Цвет контура (можно задать статически или через компонент, например, белый)
        Color outlineColor = Color.White;
        
        // Рисуем контур карты: четыре линии в мировых координатах
        // Верхняя линия (от xLeft до xRight на yTop)
        _spriteBatch.Draw(_pixelTexture, new Rectangle((int)xLeft, (int)yTop, (int)(xRight - xLeft), (int)lineThickness), outlineColor);
        // Нижняя линия (от xLeft до xRight на yBottom)
        _spriteBatch.Draw(_pixelTexture, new Rectangle((int)xLeft, (int)(yBottom - lineThickness), (int)(xRight - xLeft), (int)lineThickness), outlineColor);
        // Левая линия (от yTop до yBottom на xLeft)
        _spriteBatch.Draw(_pixelTexture, new Rectangle((int)xLeft, (int)yTop, (int)lineThickness, (int)(yBottom - yTop)), outlineColor);
        // Правая линия (от yTop до yBottom на xRight)
        _spriteBatch.Draw(_pixelTexture, new Rectangle((int)(xRight - lineThickness), (int)yTop, (int)lineThickness, (int)(yBottom - yTop)), outlineColor);
    }

}