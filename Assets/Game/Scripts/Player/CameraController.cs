// Gameplay : Guillaume ([Intégration] = modifié pour le projet)

using UnityEngine;
using UniQuest.Game;

namespace UniQuest.Gameplay
{
    public class CameraController : MonoBehaviour
    {
        // Référence du player.
        public Transform player;

        // [Intégration] La carte, pour ne pas filmer au-delà de ses bords
        public OverworldMap map;

        // [Intégration] La caméra de cet objet
        private Camera cam;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            cam = GetComponent<Camera>();
        }

        // [Intégration] LateUpdate est appelée après tous les Update
        void LateUpdate()
        {
            if (player == null)
            {
                return;
            }

            // Met à jour les positions x, y et z de la caméra regardant le player
            Vector3 position = new Vector3(player.position.x, player.position.y, -10);

            // [Intégration] On reste dans la carte
            transform.position = StayInsideMap(position);
        }

        // [Intégration] Empêche la caméra de dépasser les bords de la carte
        private Vector3 StayInsideMap(Vector3 position)
        {
            if (map == null || cam == null)
            {
                return position;
            }

            // Moitié de ce que voit la caméra, en hauteur et en largeur.
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            Vector3 origin = map.transform.position;
            float minX = origin.x + halfWidth;
            float maxX = origin.x + map.Width - halfWidth;
            float minY = origin.y + halfHeight;
            float maxY = origin.y + map.Height - halfHeight;

            // Si la carte est plus petite que l'écran, on la centre.
            if (minX > maxX)
            {
                position.x = origin.x + map.Width / 2f;
            }
            else
            {
                position.x = Mathf.Clamp(position.x, minX, maxX);
            }
            if (minY > maxY)
            {
                position.y = origin.y + map.Height / 2f;
            }
            else
            {
                position.y = Mathf.Clamp(position.y, minY, maxY);
            }
            return position;
        }
    }
}
