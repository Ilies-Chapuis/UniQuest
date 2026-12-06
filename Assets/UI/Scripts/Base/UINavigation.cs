using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UniQuest.UI
{
    // Navigation clavier des boutons
    public static class UINavigation
    {
        // Liste verticale
        public static void Vertical(IList<Selectable> items, bool wrap = true)
        {
            Grid(items, 1, wrap);
        }

        // Liste horizontale
        public static void Horizontal(IList<Selectable> items, bool wrap = true)
        {
            var list = Interactables(items);
            int n = list.Count;
            for (int i = 0; i < n; i++)
            {
                var nav = new Navigation { mode = Navigation.Mode.Explicit };
                if (i > 0)
                {
                    nav.selectOnLeft = list[i - 1];
                }
                else
                {
                    if (wrap)
                    {
                        nav.selectOnLeft = list[n - 1];
                    }
                    else
                    {
                        nav.selectOnLeft = null;
                    }
                }
                if (i < n - 1)
                {
                    nav.selectOnRight = list[i + 1];
                }
                else
                {
                    if (wrap)
                    {
                        nav.selectOnRight = list[0];
                    }
                    else
                    {
                        nav.selectOnRight = null;
                    }
                }
                list[i].navigation = nav;
            }
        }

        // Grille
        public static void Grid(IList<Selectable> items, int columns, bool wrap = true)
        {
            var list = Interactables(items);
            int n = list.Count;
            if (n == 0 || columns < 1) return;

            for (int i = 0; i < n; i++)
            {
                int col = i % columns;
                var nav = new Navigation { mode = Navigation.Mode.Explicit };

                if (columns > 1)
                {
                    if (col > 0)
                    {
                        nav.selectOnLeft = list[i - 1];
                    }
                    else
                    {
                        if (wrap)
                        {
                            nav.selectOnLeft = list[Mathf.Min(i + columns - 1, n - 1)];
                        }
                        else
                        {
                            nav.selectOnLeft = null;
                        }
                    }
                    if ((col < columns - 1 && i + 1 < n))
                    {
                        nav.selectOnRight = list[i + 1];
                    }
                    else
                    {
                        if (wrap)
                        {
                            nav.selectOnRight = list[i - col];
                        }
                        else
                        {
                            nav.selectOnRight = null;
                        }
                    }
                }

                int up = i - columns;
                int down = i + columns;
                if (up >= 0) nav.selectOnUp = list[up];
                else if (wrap) nav.selectOnUp = list[LastInColumn(col, columns, n)];

                if (down < n) nav.selectOnDown = list[down];
                else if (wrap)
                {
                    if (col < n)
                    {
                        nav.selectOnDown = list[col];
                    }
                    else
                    {
                        nav.selectOnDown = list[0];
                    }
                }
                else if (i / columns < (n - 1) / columns) nav.selectOnDown = list[n - 1];

                list[i].navigation = nav;
            }
        }

        private static int LastInColumn(int col, int columns, int count)
        {
            int last = col;
            while (last + columns < count) last += columns;
            if (last < count)
            {
                return last;
            }
            else
            {
                return count - 1;
            }
        }

        private static List<Selectable> Interactables(IList<Selectable> items)
        {
            var result = new List<Selectable>();
            foreach (var s in items)
                if (s != null && s.interactable && s.gameObject.activeInHierarchy) result.Add(s);

            foreach (var s in items)
                if (s != null && !result.Contains(s)) s.navigation = new Navigation { mode = Navigation.Mode.None };
            return result;
        }

        // Détruit tous les enfants d'un conteneur
        public static void ClearChildren(Transform container)
        {
            for (int i = container.childCount - 1; i >= 0; i--)
            {
                var child = container.GetChild(i).gameObject;
                child.SetActive(false);
                Object.Destroy(child);
            }
        }
    }
}
