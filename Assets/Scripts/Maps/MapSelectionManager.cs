using UnityEngine;
using UnityEngine.SceneManagement;

public class MapSelectionManager : MonoBehaviour
{
    [SerializeField] private MapCatalog catalog;
    [SerializeField] private string gameplayScenePrefix = "Map_";

    public MapCatalog Catalog => catalog;

    public void LoadMapById(string mapId)
    {
        if (catalog == null)
        {
            Debug.LogError("MapCatalog belum dipasang pada MapSelectionManager.");
            return;
        }

        MapEntry entry = catalog.FindById(mapId);
        if (entry == null)
        {
            Debug.LogError("ID map tidak ditemukan: " + mapId);
            return;
        }

        string sceneName = gameplayScenePrefix + entry.id;
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning("Scene belum tersedia di Build Settings: " + sceneName);
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}
