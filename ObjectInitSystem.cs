using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class ObjectInitSystem : IEcsInitSystem
{
    private EcsWorld _world;
    private SpriteBatch _spriteBatch;
    private GraphicsDevice _graphicsDevice;

    private int _width = 50;
    private int _height = 50;

    public ObjectInitSystem(EcsWorld world, GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
    {
        _world = world;
        _graphicsDevice = graphicsDevice;
        _spriteBatch = spriteBatch;
    }

    public void Init(IEcsSystems systems)
    {
        for (int i = 0; i < 550; i++)
        {
            
            // Создаём сущность для объекта
            int entity = _world.NewEntity();
            
            // Добавляем компоненты
            ref GameObject gameObject = ref _world.GetPool<GameObject>().Add(entity);
            
            // Получаем центр экрана
            Vector2 screenCenter = new Vector2(
                _graphicsDevice.Viewport.Width / 2f,   // X-центр
                _graphicsDevice.Viewport.Height / 2f   // Y-центр
            );
            
            // Устанавливаем позицию так, чтобы центр объекта (bounds) был в центре экрана
            // Поскольку bounds 50x50, вычитаем половину размера (25x25) от screenCenter
            gameObject.Position = new Vector2(-100, 0) - new Vector2(_width/2, _height/2);
            
            gameObject.Texture = GenerateSquareHollowTexture();
            gameObject.Scale = new Vector2(1, 1);
            
            // Bounds: верхний левый угол теперь в скорректированной позиции, так что центр bounds совпадает с screenCenter
            ref Bounds bounds = ref _world.GetPool<Bounds>().Add(entity);
            bounds.Width = _width;
            bounds.Height = _height;
            bounds.Rectangle = new Rectangle((int)gameObject.Position.X - _width/2, (int)gameObject.Position.Y - _height/2, _width, _height);
            
            ref Movement movement = ref _world.GetPool<Movement>().Add(entity);
            movement.Speed = 100;
            _world.GetPool<Clickable>().Add(entity);  // Объект кликабельный
            _world.GetPool<ColorComponent>().Add(entity).Value = Color.White;  // Начальный цвет

            ref PathComponent path = ref _world.GetPool<PathComponent>().Add(entity);
        }
    }

    private Texture2D GenerateSquareHollowTexture()
{
    Texture2D texture = new Texture2D(_graphicsDevice, _width, _height);
    Color[] data = new Color[_width * _height];
    
    int borderThickness = 3;
    for (int y = 0; y < _height; y++)
    {
        for (int x = 0; x < _width; x++)
        {
            int index = y * _width + x;
            // Проверяем, находится ли пиксель в пределах границы заданной толщины
            if (x < borderThickness || x >= _width - borderThickness || 
                y < borderThickness || y >= _height - borderThickness)
            {
                data[index] = Color.White;  // Граница белая
            }
            else
            {
                data[index] = Color.Transparent;  // Центр прозрачный
            }
        }
    }
    
    texture.SetData(data);
    return texture;
}


}
