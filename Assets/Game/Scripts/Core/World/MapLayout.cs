using System;
using System.Collections.Generic;

namespace UniQuest.Core
{
    // La carte en texte
    public class MapLayout
    {
        public const char Void = ' ';

        private readonly char[,] cells;

        public int Width { get; }
        public int Height { get; }

        public MapLayout(int width, int height, char fill = Void)
        {
            Width = width;
            Height = height;
            cells = new char[width, height];
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    cells[x, y] = fill;
        }

        // Lit une carte depuis du texte
        public static MapLayout Parse(string text)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            var lines = new List<string>(text.Replace("\r", "").Split('\n'));

            while (lines.Count > 0 && lines[0].Trim().Length == 0) lines.RemoveAt(0);
            while (lines.Count > 0 && lines[lines.Count - 1].Trim().Length == 0) lines.RemoveAt(lines.Count - 1);
            if (lines.Count == 0) throw new FormatException("Carte vide.");

            int width = 0;
            foreach (var l in lines) width = Math.Max(width, l.Length);

            var map = new MapLayout(width, lines.Count);
            for (int row = 0; row < lines.Count; row++)
            {
                int y = lines.Count - 1 - row;
                for (int x = 0; x < lines[row].Length; x++)
                    map.cells[x, y] = lines[row][x];
            }
            return map;
        }

        public bool InBounds(int x, int y)
        {
            return x >= 0 && y >= 0 && x < Width && y < Height;
        }

        public char Get(int x, int y)
        {
            if (InBounds(x, y))
            {
                return cells[x, y];
            }
            else
            {
                return Void;
            }
        }

        public void Set(int x, int y, char c)
        {
            if (InBounds(x, y)) cells[x, y] = c;
        }

        public List<(int x, int y)> FindAll(char c)
        {
            var list = new List<(int x, int y)>();
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    if (cells[x, y] == c) list.Add((x, y));
            return list;
        }
    }
}
