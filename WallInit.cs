using System;
using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

struct Vector2r
{
    public Vector2 position;
    public float rotation;

    public Vector2r(float x, float y, float r = 0)
    {
        position = new Vector2(x, y);
        rotation = r;
    }
}
class WallInit : IEcsInitSystem
{
    private EcsWorld _world;
    private GraphicsDevice _graphicsDevice;

    private Vector2r[] positions;
    public WallInit(EcsWorld world, GraphicsDevice graphicsDevice)
    {
        _world = world;
        _graphicsDevice = graphicsDevice;
    }


    public void Init(IEcsSystems systems)
    {

        positions = new Vector2r[] {
            new Vector2r(100, 200, 80),
            new Vector2r(400, 200, 250),

             };

        for (int i = 0; i < positions.Length; i++)
        {
            var entity = _world.NewEntity();
            Console.WriteLine($"Создаю стену {i} на позиции {positions[i]}");

            ref Health health = ref _world.GetPool<Health>().Add(entity);
            ref GameObject gameObject = ref _world.GetPool<GameObject>().Add(entity);
            gameObject.Texture = GenerateSquareTexture();
            gameObject.Position = positions[i].position;
            gameObject.Scale = new Vector2(0.5f, 10f);
            gameObject.Rotation = positions[i].rotation;  // Поворот в радианах (0 = вертикально). Измени на другое значение для теста (например, MathHelper.Pi / 4f для 45 градусов)

            ref Wall wall = ref _world.GetPool<Wall>().Add(entity);

            wall.realWidth = gameObject.Texture.Width * gameObject.Scale.X;   // 32 * 0.5 = 16 пикселей
            wall.realHeight = gameObject.Texture.Height * gameObject.Scale.Y; // 32 * 10 = 320 пикселей

            // Вычисление start и end с учётом rotation
            Vector2 halfHeight = new Vector2(0, wall.realHeight / 2f);  // Вектор от центра к верхнему/нижнему краю (до поворота)
            wall.start = gameObject.Position + Vector2.Transform(-halfHeight, Matrix.CreateRotationZ(gameObject.Rotation));
            wall.end = gameObject.Position + Vector2.Transform(halfHeight, Matrix.CreateRotationZ(gameObject.Rotation));
        }


    }

    private Texture2D GenerateSquareTexture()
    {
        int width = 32;
        int height = 32;
        Vector2 center = new Vector2(width / 2f, height / 2f); // Не используется в этом примере, но оставлено для совместимости

        Texture2D texture = new Texture2D(_graphicsDevice, width, height);
        Color[] data = new Color[width * height];

        // Заполняем массив цветом для создания сплошного прямоугольника
        // Используем белый цвет (Color.White) для обычного прямоугольника
        // Если нужен другой цвет, замените на нужный, например Color.Red
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = Color.White;
        }

        texture.SetData(data);
        return texture;
    }

}