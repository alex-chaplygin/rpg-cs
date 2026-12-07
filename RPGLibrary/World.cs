using System;
using System.Collections.Generic;
using System.Text;

namespace RPGLibrary
{
    /// <summary>
    /// Игровой мир
    /// </summary>
    public static class World
    {
        /// <summary>
        /// Ширина мира
        /// </summary>
        private static int width;

        /// <summary>
        /// Высота мира
        /// </summary>
        private static int height;

        /// <summary>
        /// матрица карт мира
        /// </summary>
        private static Map[,] grid;

        /// <summary>
        /// Текущая карта
        /// </summary>
        private static Map currentMap;

        /// <summary>
        /// Текущая карта по x
        /// </summary>
        private static int currentX;

        /// <summary>
        /// Текущая карта по y
        /// </summary>
        private static int currentY;

        /// <summary>
        /// Инициализация мира
        /// </summary>
        /// <param name="width">Ширина</param>
        /// <param name="height">Высота</param>
        public static void Init(int width, int height)
        {
            World.width = width;
            World.height = height;

            grid = new Map[width, height];
        }

        /// <summary>
        /// Добавление карты в мир
        /// </summary>
        /// <param name="x">Координата x</param>
        /// <param name="y">Координата y</param>
        /// <param name="m">Карта m</param>
        public static void SetMap(int x, int y, Map m)
        {
            grid[x, y] = m;
        }

        /// <summary>
        /// Изменяет текущую карту по индексу
        /// </summary>
        /// <param name="x">Координата x</param>
        /// <param name="y">Координата y</param>
        public static void SetCurrentMapWithIndex(int x, int y)
        {
            currentMap = grid[x, y];
            currentX = x;
            currentY = y;
        }
    }
}
