using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using RTS;

public class FpsSystem : IEcsRunSystem
{
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;
    private float _fpsAccumulator;
    private int _fpsCount;
    private float _timeAccumulator;
    private float _displayFps;

    public FpsSystem(SpriteBatch spriteBatch, SpriteFont font)
    {
        _spriteBatch = spriteBatch;
        _font = font;
        _fpsAccumulator = 0f;
        _fpsCount = 0;
        _timeAccumulator = 0f;
        _displayFps = 0f;
    }

    public void Run(IEcsSystems systems)
    {
        // Расчет FPS с сглаживанием (обновление каждые 0.5 секунды для стабильности)
        float deltaTime = (float)Game1.DeltaTime;
        _fpsAccumulator += 1f / deltaTime;
        _fpsCount++;
        _timeAccumulator += deltaTime;

        if (_timeAccumulator >= 0.5f)
        {
            _displayFps = _fpsAccumulator / _fpsCount;
            _fpsAccumulator = 0f;
            _fpsCount = 0;
            _timeAccumulator = 0f;
        }

        // Рендеринг (предполагается, что SpriteBatch уже begun в другом месте, например, в основной рендер-системе;
        // если нет — добавьте _spriteBatch.Begin() перед DrawString и _spriteBatch.End() после)
        _spriteBatch.DrawString(_font, $"FPS: {_displayFps:F0}", new Vector2(10, 10), Color.White);
    }
}
