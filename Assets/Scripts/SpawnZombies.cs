using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Pool;
public class SpawnZombies : MonoBehaviour
{
    public float CurrentZombieSpeed = 10f;
    private int ZombieinScene;
    private float SpawnZombie = 2;
    public TextMeshProUGUI finishgametext;
    private MoveSoldier movethegame;
    public int numberofWaves = 1;
    private int NextWave = 12,firstzombie = 2;
    [HideInInspector] public int SpawnTimes = 10,cloneSpawnTimes = 10;
    private float zRange = 22f;
    private bool iswavestarting = false;
    public TextMeshProUGUI WavesText;
    private float xRange = 30f;
    public GameObject zombie;
    public GameObject bossZombie;
    public ObjectPool<GameObject> Zombiepool;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movethegame = FindFirstObjectByType<MoveSoldier>();
        Zombiepool = new ObjectPool<GameObject>(CreateZombie, OnGetZombie, OnReleaseZombie, OnDestroyZombie,true,5,10);
    }

    // Update is called once per frame
    void Update()
    {
        ZombieinScene = FindObjectsOfType<MoveZombies>().Length;

        if (SpawnTimes == 0 && ZombieinScene == 0 && !iswavestarting)
        {
            CurrentZombieSpeed += 3f;
            SpawnZombie -= 0.5f;
            iswavestarting = true;
            cloneSpawnTimes += 10;
            StartCoroutine(WaitToNextWave());
            StartCoroutine(showWaveText());
        }
    }

    public void spawnZombies()
    {
        if (movethegame.isGamestart)
        {
            if (SpawnTimes > 0 && SpawnTimes != 50)
            {
                Vector3 SpawnPos = new Vector3(Random.Range(-xRange, xRange), 0, zRange);
                GameObject obj = Zombiepool.Get();
                obj.transform.position = SpawnPos;
                obj.transform.rotation = zombie.transform.rotation;
                SpawnTimes--;
                Invoke("spawnZombies", SpawnZombie);
            }
            else if (SpawnTimes == 50)
            {
                Vector3 SpawnPos = new Vector3(Random.Range(-xRange, xRange), 0, zRange);
                Instantiate(bossZombie, SpawnPos, bossZombie.transform.rotation);
            }
        }
    }
    public IEnumerator WaitToNextWave()
    {
        yield return new WaitForSeconds(NextWave);
        movethegame.isGamestart = true;
        WavesText.gameObject.SetActive(false);
        Invoke("spawnZombies", SpawnZombie);
    }
    IEnumerator showWaveText()
    {
        yield return new WaitForSeconds(firstzombie);
        numberofWaves += 1;
        WavesText.text = "Wave: " + numberofWaves;
        WavesText.gameObject.SetActive(true);
        SpawnTimes = cloneSpawnTimes;
        iswavestarting = false;
    }
    GameObject CreateZombie()
    {
        GameObject objBullet = Instantiate(zombie);
        return objBullet;
    }
    void OnGetZombie(GameObject obj)
    {
        obj.SetActive(true);
    }
    void OnReleaseZombie(GameObject obj)
    {
        obj.SetActive(false);
    }
    void OnDestroyZombie(GameObject obj)
    {
        Destroy(obj);
    }
}
