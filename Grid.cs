using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using RTS;

public enum CellState { Empty, Occupied, Building }

public class Grid
{
    private CellState[,] _cells;
    private int _width, _height;
    private int _cellSize;

    public Grid(int cellSize, float mapWidth, float mapHeight)
    {
        _cellSize = cellSize;
        _width = (int)(mapWidth / cellSize);  // Для -300..300: (600 / 10) = 60 клеток
        _height = (int)(mapHeight / cellSize);
        _cells = new CellState[_width, _height];

        // Инициализация: все клетки пустые
        for (int x = 0; x < _width; x++)
            for (int y = 0; y < _height; y++)
                _cells[x, y] = CellState.Empty;
    }

    // Получить центр клетки по мировым координатам
    public Vector2 GetCellCenter(float worldX, float worldY)
    {
        int gridX = (int)((worldX - Game1.XLLimit) / _cellSize);
        int gridY = (int)((worldY - Game1.YLLimit) / _cellSize);
        gridX = MathHelper.Clamp(gridX, 0, _width - 1);
        gridY = MathHelper.Clamp(gridY, 0, _height - 1);
        return new Vector2(Game1.XLLimit + gridX * _cellSize + _cellSize / 2,
                           Game1.YLLimit + gridY * _cellSize + _cellSize / 2);
    }

    // Получить центр клетки по grid-координатам (без clamp, предполагает валидные координаты)
    public Vector2 GetCellCenter(int gridX, int gridY)
    {
        if (gridX < 0 || gridX >= _width || gridY < 0 || gridY >= _height)
            return Vector2.Zero;  // Или throw exception, если нужно
        return new Vector2(Game1.XLLimit + gridX * _cellSize + _cellSize / 2f,
                           Game1.YLLimit + gridY * _cellSize + _cellSize / 2f);
    }

    // Проверить, свободна ли клетка (для проходимости)
    public bool IsCellEmpty(int gridX, int gridY)
    {
        if (gridX < 0 || gridX >= _width || gridY < 0 || gridY >= _height) return false;
        return _cells[gridX, gridY] == CellState.Empty;
    }

    // Занять клетку (для строительства)
    public bool OccupyCell(int gridX, int gridY, CellState state)
    {
        if (!IsCellEmpty(gridX, gridY)) return false;
        _cells[gridX, gridY] = state;
        return true;
    }

    // Освободить клетку
    public void FreeCell(int gridX, int gridY)
    {
        if (gridX >= 0 && gridX < _width && gridY >= 0 && gridY < _height)
            _cells[gridX, gridY] = CellState.Empty;
    }

    // Получить grid-координаты по миру
    public (int gridX, int gridY) WorldToGrid(float worldX, float worldY)
    {
        int gridX = (int)((worldX - Game1.XLLimit) / _cellSize);
        int gridY = (int)((worldY - Game1.YLLimit) / _cellSize);
        return (MathHelper.Clamp(gridX, 0, _width - 1), MathHelper.Clamp(gridY, 0, _height - 1));
    }

    // Получить grid-координаты по миру (без clamp, возвращает (-1,-1) если вне границ)
    public (int gridX, int gridY) WorldToGridUnchecked(float worldX, float worldY)
    {
        int gridX = (int)((worldX - Game1.XLLimit) / _cellSize);
        int gridY = (int)((worldY - Game1.YLLimit) / _cellSize);
        if (gridX < 0 || gridX >= _width || gridY < 0 || gridY >= _height)
            return (-1, -1);
        return (gridX, gridY);
    }

    // Поиск пути по сетке (A* с 8 направлениями: ортогональ + диагональ)
    // Возвращает список центров клеток пути (Vector2), включая старт и цель
    // Учитывает только Empty клетки; Occupied/Building — препятствия
    // Диагонали используются, если они дешевле (стоимость √2 ≈ 1.414 для диагонали, 1 для орто)
    public List<Vector2> FindPath(Vector2 startWorldPos, Vector2 targetWorldPos)
    {
        var (startX, startY) = WorldToGridUnchecked(startWorldPos.X, startWorldPos.Y);  // Убрал (int), чтобы не терять точность; WorldToGridUnchecked принимает float
        var (targetX, targetY) = WorldToGridUnchecked(targetWorldPos.X, targetWorldPos.Y);

        // Проверка валидности и проходимости
        if (startX == -1 || targetX == -1 || !IsCellEmpty(startX, startY) || !IsCellEmpty(targetX, targetY))
            return new List<Vector2>();

        if (startX == targetX && startY == targetY)
            return new List<Vector2> { startWorldPos };  // Возвращаем текущую позицию, если цель в той же клетке

        // A* с приоритетом
        List<(int x, int y)> openList = new List<(int x, int y)>();
        HashSet<(int x, int y)> closedList = new HashSet<(int x, int y)>();
        float[,] gCost = new float[_width, _height];
        float[,] hCost = new float[_width, _height];
        (int x, int y)[,] parent = new (int x, int y)[_width, _height];

        // Инициализация
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                gCost[x, y] = float.MaxValue;
                hCost[x, y] = float.MaxValue;
                parent[x, y] = (-1, -1);
            }
        }

        gCost[startX, startY] = 0;
        hCost[startX, startY] = Heuristic(startX, startY, targetX, targetY);
        openList.Add((startX, startY));

        // 8 направлений: орто + диагональ
        int[] dx = { -1, 0, 1, -1, 1, -1, 0, 1 };
        int[] dy = { -1, -1, -1, 0, 0, 1, 1, 1 };
        float[] moveCost = { 1.414f, 1f, 1.414f, 1f, 1f, 1.414f, 1f, 1.414f };  // Диагональ √2

        bool found = false;
        while (openList.Count > 0)
        {
            // Найти узел с минимальным fCost
            int bestIndex = 0;
            float bestFCost = gCost[openList[0].x, openList[0].y] + hCost[openList[0].x, openList[0].y];
            for (int i = 1; i < openList.Count; i++)
            {
                float fCost = gCost[openList[i].x, openList[i].y] + hCost[openList[i].x, openList[i].y];
                if (fCost < bestFCost || (fCost == bestFCost && hCost[openList[i].x, openList[i].y] < hCost[openList[bestIndex].x, openList[bestIndex].y]))
                {
                    bestFCost = fCost;
                    bestIndex = i;
                }
            }

            var current = openList[bestIndex];
            openList.RemoveAt(bestIndex);
            closedList.Add(current);

            if (current.x == targetX && current.y == targetY)
            {
                found = true;
                break;
            }

            for (int d = 0; d < 8; d++)
            {
                int nx = current.x + dx[d];
                int ny = current.y + dy[d];
                if (nx >= 0 && nx < _width && ny >= 0 && ny < _height && IsCellEmpty(nx, ny) && !closedList.Contains((nx, ny)))
                {
                    float tentativeGCost = gCost[current.x, current.y] + moveCost[d];
                    if (tentativeGCost < gCost[nx, ny])
                    {
                        gCost[nx, ny] = tentativeGCost;
                        hCost[nx, ny] = Heuristic(nx, ny, targetX, targetY);
                        parent[nx, ny] = current;
                        if (!openList.Contains((nx, ny)))
                            openList.Add((nx, ny));
                    }
                }
            }
        }

        if (!found)
            return new List<Vector2>();

        // Восстановление пути
        List<Vector2> path = new List<Vector2>();
        int cx = targetX, cy = targetY;
        while (cx != -1)
        {
            path.Add(GetCellCenter(cx, cy));
            var p = parent[cx, cy];
            cx = p.x;
            cy = p.y;
        }
        path.Reverse();

        // Если стартовая позиция не совпадает с центром стартовой клетки, вставляем её в начало пути
        // Это позволяет юниту начинать движение прямо с текущей позиции, без шага к центру клетки
        Vector2 startCenter = GetCellCenter(startX, startY);
        if (Vector2.Distance(startWorldPos, startCenter) > 0.01f)  // Небольшой tolerance для floating-point
        {
            path.Insert(0, startWorldPos);
        }

        // Сглаживание пути для эффективных точек
        path = SmoothPath(path, point => IsWalkable(point));

        return path;
    }


    // Эвристика для A* (манхэттенское расстояние для орто, адаптировано для диагоналей)
    private float Heuristic(int x1, int y1, int x2, int y2)
    {
        int dx = Math.Abs(x1 - x2);
        int dy = Math.Abs(y1 - y2);
        return 1f * (dx + dy) + (1.414f - 2 * 1f) * Math.Min(dx, dy);  // Диагональная эвристика
    }

    // Проверка проходимости точки (для сглаживания)
    private bool IsWalkable(Vector2 point)
    {
        var (gx, gy) = WorldToGridUnchecked(point.X, point.Y);
        return gx != -1 && IsCellEmpty(gx, gy);
    }

    // Сглаживание пути: удаление ненужных waypoints, если прямая линия свободна
    public static List<Vector2> SmoothPath(List<Vector2> originalWaypoints, Func<Vector2, bool> isWalkable)
    {
        if (originalWaypoints == null || originalWaypoints.Count <= 2) return originalWaypoints;

        List<Vector2> smoothed = new List<Vector2> { originalWaypoints[0] };

        int currentIndex = 0;
        while (currentIndex < originalWaypoints.Count - 1)
        {
            int farthest = currentIndex + 1;
            for (int i = currentIndex + 2; i < originalWaypoints.Count; i++)
            {
                if (LineOfSight(originalWaypoints[currentIndex], originalWaypoints[i], isWalkable))
                {
                    farthest = i;
                }
                else
                {
                    break;
                }
            }
            smoothed.Add(originalWaypoints[farthest]);
            currentIndex = farthest;
        }

        return smoothed;
    }

    // Проверка линии видимости (упрощенная, для сетки)
    private static bool LineOfSight(Vector2 start, Vector2 end, Func<Vector2, bool> isWalkable)
    {
        Vector2 dir = end - start;
        float distance = dir.Length();
        if (distance == 0) return true;
        dir.Normalize();
        int steps = (int)(distance / 0.5f);  // Шаг 0.5 для точности

        for (int i = 1; i <= steps; i++)
        {
            Vector2 point = start + dir * (i * 0.5f);
            if (!isWalkable(point)) return false;
        }
        return true;
    }

    // Альтернативный метод: поиск пути по grid-координатам (если уже знаете их)
    public List<Vector2> FindPath(int startX, int startY, int targetX, int targetY)
    {
        Vector2 startWorld = GetCellCenter(startX, startY);
        Vector2 targetWorld = GetCellCenter(targetX, targetY);
        return FindPath(startWorld, targetWorld);
    }

    // Свойства для рендеринга
    public int Width => _width;
    public int Height => _height;
    public int CellSize => _cellSize;
}
