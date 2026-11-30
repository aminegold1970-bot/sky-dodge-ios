using UnityEngine;

namespace SkyDodge
{
    // Boots the game even from an empty scene, so the committed scene can stay tiny.
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartGame()
        {
            foreach (Camera camera in Object.FindObjectsOfType<Camera>())
                Object.Destroy(camera.gameObject);

            var root = new GameObject("SkyDodge");
            root.AddComponent<SkyDodgeGame>();
        }
    }
}
