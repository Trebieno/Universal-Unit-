using System.Collections.Generic;
using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

struct Health
{
    public int value;
    public int max;
}


struct Skills
{
    public int strength;
    public int dexterity;
    public int intelligence;
    public int endurance;
    public int charisma;
}

struct Character
{
    public int money;

}


struct GameObject : IEcsAutoReset<GameObject>
{
    public Texture2D Texture;
    public Vector2 Scale;
    public float Rotation;
    public bool Active;

    public Vector2 Position;

    public void AutoReset(ref GameObject c)
    {
        c.Active = true;
        c.Scale = new Vector2(1, 1);
    }
}

struct Movement
{
    public float Speed;
    public Vector2 Target;
    public Vector2 FinishPoint;
    public Vector2 NewFinishPoint;
}

struct Player
{
    
}

struct Wall
{
    public float realWidth;
    public float realHeight;

    public Vector2 start;
    public Vector2 end;
}

public struct SelectionBox
{
    public Vector2 StartPosition;  // Начальная позиция (где нажали)
    public Vector2 CurrentPosition;  // Текущая позиция курсора
    public bool IsActive;  // Активно ли выделение
    public Rectangle Bounds;  // Вычисляемые границы для рендеринга и логики
}

public struct Bounds : IEcsAutoReset<Bounds>
{
    public int Width;
    public int Height;
    public Rectangle Rectangle;  // Область клика

    public void AutoReset(ref Bounds c)
    {
        c.Width = 50;
        c.Height = 50;
    }
}

public struct Clickable
{
    // Пустой маркер-компонент (можно добавить поля, если нужно, например, тип объекта)
}

public struct Selected
{
    // Маркер для выделенных объектов
}

public struct ColorComponent
{
    public Color Value;  // Текущий цвет объекта
}

public struct PathComponent : IEcsAutoReset<PathComponent>
{ 
    public List<Vector2> Waypoints; 
    public int CurrentWaypointIndex;

    public void AutoReset(ref PathComponent c)
    {
        c.CurrentWaypointIndex = 0;
    }

}