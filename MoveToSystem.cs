using System;
using System.Collections.Generic;
using Leopotam.EcsLite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using RTS;

public class MoveToSystem : IEcsInitSystem, IEcsRunSystem
{
    private EcsWorld _world;
    private EcsFilter _filter;

    private Camera _camera;

    public MoveToSystem(EcsWorld world, Camera camera)
    {
        _world = world;
        _camera = camera;
    }

    public void Init(IEcsSystems systems)
    {
        _filter = _world.Filter<Movement>().Inc<GameObject>().Inc<Selected>().End();
    }

    public void Run(IEcsSystems systems)
{
    // Если левая кнопка только что нажата (предполагаю, вы имели в виду правую, как в коде)
    if (Game1.CurrentMouseState.RightButton == ButtonState.Pressed && Game1.PreviousMouseState.RightButton == ButtonState.Released)
    {
        // Получить список выделенных юнитов
        var selectedEntities = new List<int>();
        foreach (var entity in _filter)
        {
            selectedEntities.Add(entity);
        }
        
        int unitCount = selectedEntities.Count;
        if (unitCount == 0) return;
        
        Vector2 formationCenter = Game1.MouseGlobalPosition;
        float formationRadius = _filter.GetEntitiesCount(); // Радиус формации (настройте по размеру клеток/юнитов)
        
        for (int i = 0; i < unitCount; i++)
        {
            ref var movement = ref _world.GetPool<Movement>().Get(selectedEntities[i]);
            
            if (unitCount == 1)
            {
                // Один юнит идёт прямо к центру
                movement.NewFinishPoint = formationCenter;
            }
            else
            {
                // Круговая формация: равномерное распределение по кругу
                float angle = (i / (float)unitCount) * MathHelper.TwoPi; // Угол в радианах (0-2π)
                Vector2 offset = new Vector2(
                    (float)Math.Cos(angle) * formationRadius,
                    (float)Math.Sin(angle) * formationRadius
                );
                movement.NewFinishPoint = formationCenter + offset;
            }
        }
    }
}

}