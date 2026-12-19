using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Pool;
public class GameManager : MonoBehaviour
{
    private AudioSource SoundBAckGroud;
    public AudioClip SoundBackGroundClip;
    public BossHealthandDeath ZombieBarHealth;
    private MoveSoldier movethegame;
    public Button StartGameButton;
    private SpawnZombies spawnzombie;
    public GameObject gamescreen;
    private int start = 2;
    private int started = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnzombie = FindFirstObjectByType<SpawnZombies>();
        StartGameButton.onClick.AddListener(StartGame);
        movethegame = FindFirstObjectByType<MoveSoldier>();
        SoundBAckGroud = gameObject.AddComponent<AudioSource>();
        SoundBAckGroud.clip = SoundBackGroundClip;
        SoundBAckGroud.loop = true;
        SoundBAckGroud.volume = 0.3f;
        SoundBAckGroud.Play();
    }
    public void StartGame()
    {
        gamescreen.gameObject.SetActive(false);
        StartCoroutine(BeforeStartTheGame());
    }
    IEnumerator BeforeStartTheGame()
    {
        yield return new WaitForSeconds(start);
        spawnzombie.WavesText.text = "Wave: " + "1";
        spawnzombie.WavesText.gameObject.SetActive(true);
        movethegame.HeartText.gameObject.SetActive(true);
        StartCoroutine(TheGameIsStarted());
    }
    IEnumerator TheGameIsStarted()
    {
        yield return new WaitForSeconds(started);
        spawnzombie.WavesText.gameObject.SetActive(false);
        movethegame.isGamestart = true;
        yield return new WaitForSeconds(start);
        spawnzombie.spawnZombies();
    }

    public void zombietouchesthesoldier()
    {
        StartCoroutine(resetgame());
    }
    IEnumerator resetgame()
    {
        yield return new WaitForSeconds(start);
        if (ZombieBarHealth != null)
        {
            ZombieBarHealth.Healthbar.gameObject.SetActive(false);
        }
        MoveZombies[] allZombies = FindObjectsByType<MoveZombies>(FindObjectsSortMode.None);
        foreach (MoveZombies Z in allZombies)
        {
            if (Z.gameObject.CompareTag("bossZombie"))
                Destroy(Z.gameObject);
            else 
            spawnzombie.Zombiepool.Release(Z.gameObject);
        }
        movethegame.soldieranimation.SetTrigger("Back");
        movethegame.transform.position = new Vector3(0,0,-20);
        movethegame.transform.rotation = Quaternion.Euler(0,0,0);
        spawnzombie.SpawnTimes = spawnzombie.cloneSpawnTimes;
        spawnzombie.WavesText.text = "Wave: " + spawnzombie.numberofWaves;
        spawnzombie.WavesText.gameObject.SetActive(true);
        spawnzombie.StartCoroutine(spawnzombie.WaitToNextWave());
    }
}
