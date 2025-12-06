using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class PlayerInitSystem : IEcsInitSystem
{
    private EcsWorld _world;
    private GraphicsDevice _graphicsDevice; 

    private int _width = 30;
    private int _height = 30;

    private float _speed = 160;
    public PlayerInitSystem(EcsWorld world, GraphicsDevice graphicsDevice)
    {
        _world = world;
        _graphicsDevice = graphicsDevice;
    }

    public void Init(IEcsSystems systems)
    {
        var entity = _world.NewEntity();

        // Добавляем компоненты (порядок не критичен, но логично группировать)
        ref Health health = ref _world.GetPool<Health>().Add(entity);
        ref Skills skills = ref _world.GetPool<Skills>().Add(entity);
        ref Character character = ref _world.GetPool<Character>().Add(entity);
        ref GameObject gameObject = ref _world.GetPool<GameObject>().Add(entity);
        ref Player player = ref _world.GetPool<Player>().Add(entity);
        ref Movement movement = ref _world.GetPool<Movement>().Add(entity);
        movement.Speed = _speed;

        ref PathComponent path = ref _world.GetPool<PathComponent>().Add(entity);

        Vector2 screenCenter = new Vector2(
            _graphicsDevice.Viewport.Width / 2f,
            _graphicsDevice.Viewport.Height / 2f
        );

        gameObject.Position = new Vector2(-100, 0) - new Vector2(_width/2, _width/2);

        gameObject.Texture = GenerateCircleTexture();
        gameObject.Scale = new Vector2(1, 1);

        ref Bounds bounds = ref _world.GetPool<Bounds>().Add(entity);
        bounds.Width = _width;
        bounds.Height = _height;
        bounds.Rectangle = new Rectangle((int)gameObject.Position.X - _width/2, (int)gameObject.Position.Y - _height/2, _width, _height);
        
        _world.GetPool<Clickable>().Add(entity);  // Объект кликабельный
        _world.GetPool<ColorComponent>().Add(entity).Value = Color.White;
    }

    private Texture2D GenerateCircleTexture()
    {
        int radius = 15;  // Радиус круга
        Vector2 center = new Vector2(_width / 2f, _height / 2f);

        Texture2D texture = new Texture2D(_graphicsDevice, _width, _height);
        Color[] data = new Color[_width * _height];

        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                if (distance <= radius)
                {
                    data[y * _width + x] = Color.White;  // Внутри круга — белый
                }
                else
                {
                    data[y * _width + x] = Color.Transparent;  // Снаружи — прозрачный
                }
            }
        }

        texture.SetData(data);
        return texture;
    }
}
