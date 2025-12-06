using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RTS;

public class Camera
{
    public Vector2 Position = Vector2.Zero;
    public float Zoom = 1f;
    public float Rotation = 0f;
    public Vector2 Origin = Vector2.Zero;

    private Viewport _viewport;
    private GraphicsDevice _graphicsDevice;
    private static int _lastScrollValue = 0;  // Статическая для отслеживания скролла (чтобы избежать постоянного зума)

    public Camera(Viewport viewport, GraphicsDevice graphicsDevice)
    {
        _viewport = viewport;
        _graphicsDevice = graphicsDevice;
        Origin = new Vector2(_viewport.Width / 2f, _viewport.Height / 2f);
    }

    // Новый метод: Матрица вида (View Matrix) — позиционирование и поворот камеры
    private Matrix GetViewMatrix()
    {
        return Matrix.CreateTranslation(new Vector3(-Position.X, -Position.Y, 0)) *
               Matrix.CreateRotationZ(Rotation);
    }

    // Полная трансформационная матрица для SpriteBatch (View + Scale + Offset to Origin)
    public Matrix GetTransformMatrix()
    {
        Matrix viewMatrix = GetViewMatrix();  // Используем новый метод для ясности
        return viewMatrix *
               Matrix.CreateScale(Zoom) *
               Matrix.CreateTranslation(new Vector3(Origin.X, Origin.Y, 0));
    }

    public void Init()
    {
        
        
    }

    public void Update(float deltaTime)
    {
        KeyboardState keyboard = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();

        // Устанавливаем базовую скорость, а затем проверяем Shift для ускорения
        float speed = 1f;
        if (keyboard.IsKeyDown(Keys.LeftShift))
        {
            speed = 2.5f;  // Ускоренная скорость при нажатом Shift
        }

        // Вычисляем направление движения с использованием текущей скорости
        Vector2 moveDirection = Vector2.Zero;
        if (keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up)) moveDirection.Y -= speed;
        if (keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down)) moveDirection.Y += speed;
        if (keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left)) moveDirection.X -= speed;
        if (keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right)) moveDirection.X += speed;

        // Если есть движение, нормализуем вектор для равномерной скорости во всех направлениях
        // и применяем скорость заново (поскольку нормализация делает длину 1)
        if (moveDirection != Vector2.Zero)
        {
            moveDirection.Normalize();
            moveDirection *= speed;  // Применяем скорость после нормализации
            Position += moveDirection * 300f * deltaTime;  // 300f — ваш базовый множитель скорости
        }

        // Зум колесом мыши (без изменений)
        if (mouse.ScrollWheelValue > _lastScrollValue)
        {
            Zoom *= 1.1f;
        }
        else if (mouse.ScrollWheelValue < _lastScrollValue)
        {
            Zoom /= 1.1f;
        }
        _lastScrollValue = mouse.ScrollWheelValue;

        Zoom = MathHelper.Clamp(Zoom, 0.1f, 5f);

        // Опционально: Ограничения позиции (без изменений)
        Position.X = MathHelper.Clamp(Position.X, Game1.XLLimit, Game1.XRLimit);
        Position.Y = MathHelper.Clamp(Position.Y, Game1.YLLimit, Game1.YRLimit);
    }


    public Vector2 ScreenToWorld(Vector2 screenPos)
    {
        // Центр экрана (предполагаем, что размеры экрана доступны из Game1)
        Vector2 screenCenter = new Vector2(Game1.Xmap / 2f, Game1.Ymap / 2f);
        
        // Формула: (экранная позиция - центр экрана) / зум + позиция камеры
        return (screenPos - screenCenter) / Zoom + Position;
    }

    // Дополнительно: метод для обратного преобразования (WorldToScreen), если понадобится
    public Vector2 WorldToScreen(Vector2 worldPos)
    {
        Vector2 screenCenter = new Vector2(Game1.Xmap / 2f, Game1.Ymap / 2f);
        return (worldPos - Position) * Zoom + screenCenter;
    }
}
