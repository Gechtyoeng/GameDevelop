using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // optional if you use TextMeshPro

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject mushroomPrefab;
    public GameObject monsterPrefab;
    public int mushroomCount = 30;
    public int monsterCount = 10;
    public BoxCollider spawnArea; 

    public TextMeshProUGUI uiStatus;
    public GameObject winPanel;
    public GameObject losePanel;

    void Awake() { Instance = this; }

    void Start()
    {
        SpawnObjects(mushroomPrefab, mushroomCount);
        SpawnObjects(monsterPrefab, monsterCount);
        UpdateUI();
    }

    void SpawnObjects(GameObject prefab, int count)
    {
        Bounds b = spawnArea.bounds;
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(b.min.x, b.max.x),
                b.max.y + 0.4f, 
                Random.Range(b.min.z, b.max.z)
            );
            Instantiate(prefab, pos, Quaternion.Euler(0, Random.Range(0, 360), 0));
        }
    }

    public void MushroomEaten(GameObject mushroom)
    {
        Destroy(mushroom);
        UpdateUI();
        if (GameObject.FindGameObjectsWithTag("Mushroom").Length == 0)
        {
            Lose();
        }
    }

    public void MonsterKilled(GameObject monster)
    {
        Destroy(monster);
        UpdateUI();
        if (GameObject.FindGameObjectsWithTag("Monster").Length == 0)
        {
            Win();
        }
    }

    void UpdateUI()
    {
        if (uiStatus != null)
        {
            int mCount = GameObject.FindGameObjectsWithTag("Mushroom").Length;
            int monCount = GameObject.FindGameObjectsWithTag("Monster").Length;
            uiStatus.text = $"Mushrooms: {mCount}   Monsters: {monCount}";
        }
    }

    void Win()
    {
        Debug.Log("WIN");
        if (winPanel) winPanel.SetActive(true);
    }

    void Lose()
    {
        Debug.Log("LOSE");
        if (losePanel) losePanel.SetActive(true);
    }

    // optional restart
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
