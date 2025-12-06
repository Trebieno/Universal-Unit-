using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using RTS;

public class UnitMovement : IEcsRunSystem, IEcsInitSystem
{  
    private EcsWorld _world;
    private EcsFilter _movements;  // Фильтр: Movement + GameObject + (Selected, если нужно только выделенные)
    private EcsPool<Movement> _movementPool;
    private EcsPool<GameObject> _gameObjectPool;
    private EcsPool<Selected> _selectedPool;  // Если фильтр включает Selected
    private EcsPool<Bounds> _boundsPool;

    public UnitMovement(EcsWorld world)
    {
        _world = world;
        // Фильтр: только юниты с Movement, GameObject и Selected (чтобы двигались только выделенные)
        _movements = _world.Filter<Movement>().Inc<GameObject>().Inc<Selected>().End();
        _movementPool = _world.GetPool<Movement>();
        _gameObjectPool = _world.GetPool<GameObject>();
        _selectedPool = _world.GetPool<Selected>();
        _boundsPool = _world.GetPool<Bounds>();
    }

    public void Init(IEcsSystems systems)
    {
        _movements = _world.Filter<Movement>().Inc<GameObject>().Inc<PathComponent>().End();
    }

    public void Run(IEcsSystems systems)
{
    foreach (int entity in _movements)
    {
        ref var gameObject = ref _gameObjectPool.Get(entity);
        ref var movement = ref _movementPool.Get(entity);
        ref var path = ref _world.GetPool<PathComponent>().Get(entity);

        // Пропустить, если нет цели
        if (movement.FinishPoint == Vector2.Zero && movement.NewFinishPoint == Vector2.Zero) continue;

        
        if(movement.FinishPoint != movement.NewFinishPoint)
        {
            movement.FinishPoint = movement.NewFinishPoint;
            path.Waypoints = null;
        }

        // Найти путь, если не найден
        if (path.Waypoints == null)
        {
            path.Waypoints = Game1.WorldGrid.FindPath(gameObject.Position, movement.FinishPoint);
            if (path.Waypoints == null || path.Waypoints.Count == 0)
            {
                Console.WriteLine(1);
                // Путь невозможен — сбросить
                movement.FinishPoint = Vector2.Zero;
                path.CurrentWaypointIndex = 0;
                continue;
            }

                path.CurrentWaypointIndex = 0;
                movement.Target = path.Waypoints[0];
        }

        for (int i = 0; i < path.Waypoints.Count; i++)
        {
            Console.WriteLine(path.Waypoints[i]);
            
        }
        // Проверить, достиг ли текущего Target (с порогом)
        Vector2 direction = movement.Target - gameObject.Position;
        float distanceSquared = direction.LengthSquared();
        const float stopThresholdSquared = 1f;  // Порог для достижения

        if (distanceSquared <= stopThresholdSquared)
        {
            // Достигли текущего waypoint — установить позицию точно
            gameObject.Position = movement.Target;

            // Проверить, есть ли следующий waypoint
            if (path.CurrentWaypointIndex + 1 < path.Waypoints.Count)
            {
                // Перейти к следующему
                path.CurrentWaypointIndex++;
                movement.Target = path.Waypoints[path.CurrentWaypointIndex];
            }
            else
            {
                // Достигли конца пути — сброс
                movement.Target = Vector2.Zero;
                movement.FinishPoint = Vector2.Zero;
                path.Waypoints = null;
                path.CurrentWaypointIndex = 0;
            }

            // Обновить bounds
            ref Bounds bounds = ref _boundsPool.Get(entity);
            bounds.Rectangle.X = (int)gameObject.Position.X - bounds.Width / 2;
            bounds.Rectangle.Y = (int)gameObject.Position.Y - bounds.Height / 2;
            continue;  // Перейти к следующему entity
        }

        // Движение к Target
        float distance = MathF.Sqrt(distanceSquared);
        direction.Normalize();

        // Декселерация
        float decelerationFactor = MathHelper.Clamp(distance / 5f, 0.1f, 1f);
        float effectiveSpeed = movement.Speed * decelerationFactor;

        // Ограничить движение, чтобы не overshoot
        float moveDistance = effectiveSpeed * Game1.DeltaTime;
        moveDistance = MathHelper.Min(moveDistance, distance);

        // Ограничения по границам карты (ваш код, оставлен без изменений)
        Vector2 currentPos = gameObject.Position;
        float maxMoveX = float.MaxValue;
        float maxMoveY = float.MaxValue;

        if (direction.X > 0)
        {
            maxMoveX = (currentPos.X < Game1.XRLimit) ? (Game1.XRLimit - currentPos.X) / direction.X : 0;
        }
        else if (direction.X < 0)
        {
            maxMoveX = (currentPos.X > Game1.XLLimit) ? (Game1.XLLimit - currentPos.X) / direction.X : 0;
        }

        if (direction.Y > 0)
        {
            maxMoveY = (currentPos.Y < Game1.YRLimit) ? (Game1.YRLimit - currentPos.Y) / direction.Y : 0;
        }
        else if (direction.Y < 0)
        {
            maxMoveY = (currentPos.Y > Game1.YLLimit) ? (Game1.YLLimit - currentPos.Y) / direction.Y : 0;
        }

        float clampedMoveDistance = MathHelper.Min(moveDistance, MathHelper.Min(maxMoveX, maxMoveY));
        clampedMoveDistance = MathHelper.Max(clampedMoveDistance, 0);  // Предотвратить отрицательное

        gameObject.Position += direction * clampedMoveDistance;

        // Если движение ограничено границей, можно добавить логику (например, остановку)
        // if (clampedMoveDistance < moveDistance) { /* Snap to boundary */ }

        // Обновить bounds
        ref Bounds bounds1 = ref _boundsPool.Get(entity);
        bounds1.Rectangle.X = (int)gameObject.Position.X - bounds1.Width / 2;
        bounds1.Rectangle.Y = (int)gameObject.Position.Y - bounds1.Height / 2;
    }
}


}