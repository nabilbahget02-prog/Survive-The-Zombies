using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class BossHealthandDeath : MonoBehaviour
{
    private AudioSource BossRoar;
    public AudioClip BossRoarClip;
    public ParticleSystem BloodEffect;
    private float TimeZombieDie = 2.5f;
    private MoveZombies movethebosszombie;
    private Collider zombiebosscollider;
    private Rigidbody zombiebossrigidbody;
    private MoveSoldier movethegame;
    private SpawnZombies spawnzombie;
    public Slider Healthbar;
    private int Health = 30;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BossRoar = GetComponent<AudioSource>();
        if (BossRoar == null) BossRoar = gameObject.AddComponent<AudioSource>();
        BossRoar.priority = 0;
        movethebosszombie = GetComponent<MoveZombies>();
        zombiebosscollider = GetComponent<Collider>();
        zombiebossrigidbody = GetComponent<Rigidbody>();
        movethegame = FindFirstObjectByType<MoveSoldier>();
        spawnzombie = FindFirstObjectByType<SpawnZombies>();
        FindFirstObjectByType<GameManager>().ZombieBarHealth = this;
        BloodEffect = GameObject.Find("BloodParent").transform.Find("Blood_Effect").GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void OnEnable()
    {
        Healthbar = GameObject.Find("Canvas").transform.Find("healthbar").GetComponent<Slider>();
        Healthbar.maxValue = Health;
        Healthbar.value = Health;
        Healthbar.gameObject.SetActive(true);
        Healthbar.transform.position = Camera.main.WorldToScreenPoint(transform.position) + new Vector3(0, 80, 0);
        StartCoroutine(Roar());
    }
    void Update()
    {
        Healthbar.transform.position = Camera.main.WorldToScreenPoint(transform.position) + new Vector3(0, 80, 0);
    }
    IEnumerator Roar()
    {
        yield return new WaitForSeconds(1);
        BossRoar.PlayOneShot(BossRoarClip, 0.5f);
    }
    public void ZombieBossDie()
    {
        movethegame.isGamestart = false;
        Healthbar.gameObject.SetActive(false);
        spawnzombie.finishgametext.gameObject.SetActive(true);
        movethegame.Restartbutton.gameObject.SetActive(true);
    }

    public void TakeDamage()
    {
        Health--;
        Healthbar.value = Health;
        BloodEffect.transform.position = transform.position;
        BloodEffect.Play();
        if (Health <= 0)
        {
            movethebosszombie.isDead = true;
            zombiebossrigidbody.useGravity = false;
            zombiebosscollider.isTrigger = true;
            movethebosszombie.zombieanimation.SetTrigger("Dead");
            StartCoroutine(zombiebossisdead());
         
        }
    }
    IEnumerator zombiebossisdead()
    {
        yield return new WaitForSeconds(TimeZombieDie);
        ZombieBossDie();
        Destroy(gameObject);
    }
}
