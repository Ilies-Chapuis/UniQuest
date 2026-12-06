using UnityEngine;

namespace UniQuest.UI
{
    // Trouve les contrats dans la scène
    public static class UIServices
    {
        public static T Resolve<T>(MonoBehaviour source) where T : class
        {
            if (source != null)
            {
                var direct = source as T;
                if (direct != null) return direct;
                var onSameObject = source.GetComponent<T>();
                if (onSameObject != null) return onSameObject;
                Debug.LogWarning($"[UI] {source.name} n'implémente pas {typeof(T).Name}.", source);
            }

            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                var found = mb as T;
                if (found != null) return found;
            }
            return null;
        }
    }
}
