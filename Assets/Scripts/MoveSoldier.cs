using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Pool;
public class MoveSoldier : MonoBehaviour
{
    public AudioClip manwalk;
    private ParticleSystem BloodEffectSoldier;
    private AudioSource SFXBulletSound;
    public AudioSource SFXManSound;
    public AudioClip Bulletsound;
    public AudioClip ManScreem;
    public AudioClip BulletsoundRelode;
    public ParticleSystem ShotGun;
    private MoveZombies Thezombie;
    public Animator soldieranimation;
    public TextMeshProUGUI HeartText;
    public TextMeshProUGUI gameovertext;
    public Button Restartbutton;
    private int numberofhearts = 3;
    private GameManager gamemanager;
    private Vector3 bulletPos = new Vector3(1.245f, 2.61f, 4.65f);
    private float speed = 10f;
    private float RotateSpeed = 60f;
    private float Horizontalinput;
    private float verticalinput;
    private float xRange = 30f;
    private float zNRange = -24f, zPRange = 15.5f;
    public bool isGamestart = false;
    public GameObject bullet;
    private ObjectPool<GameObject> Bulletpool;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BloodEffectSoldier = GameObject.Find("BloodParent").transform.Find("Blood_Effect (1)").GetComponent<ParticleSystem>();
        soldieranimation = GetComponent<Animator>();
        gamemanager = FindFirstObjectByType<GameManager>();
        Bulletpool = new ObjectPool<GameObject>(CreateBullet, OnGetBullet, OnReleaseBullet, OnDestroyBullet,true,5,10);
        AudioSource[] sources = GetComponents<AudioSource>();
        SFXBulletSound = sources[0];
        SFXManSound = sources[1];
        SFXManSound.clip = manwalk;
        SFXManSound.loop = true;
        SFXManSound.volume = 0.2f;
    }

    // Update is called once per frame
    void Update()
    {
        HeartText.text = "Heart X" + numberofhearts;
        if (isGamestart)
        {
            Horizontalinput = Input.GetAxis("Horizontal");
            verticalinput = Input.GetAxis("Vertical");
            bool isMoving = Horizontalinput != 0 || verticalinput != 0;
            if (isMoving && !SFXManSound.isPlaying) SFXManSound.Play();
            else if (!isMoving && SFXManSound.isPlaying) SFXManSound.Stop();
            soldieranimation.SetBool("runFwd", verticalinput > 0);
            soldieranimation.SetBool("runBwd", verticalinput < 0);
            soldieranimation.SetBool("runRight", Horizontalinput > 0);
            soldieranimation.SetBool("runLeft", Horizontalinput < 0);
            transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalinput);
            transform.Translate(Vector3.right * Time.deltaTime * speed * Horizontalinput);
            if (Input.GetKey(KeyCode.Q))
            {
                transform.Rotate(Vector3.up, -RotateSpeed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.E))
            {
                transform.Rotate(Vector3.up, RotateSpeed * Time.deltaTime);
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Vector3 spawnthebullet = transform.position + transform.rotation * bulletPos;
                GameObject obj = Bulletpool.Get();
                obj.transform.position = spawnthebullet;
                obj.transform.rotation = transform.rotation * Quaternion.Euler(90, 0, 0);
                obj.GetComponent<MoveDestroyBullet>().SetBulletpool(Bulletpool);
                soldieranimation.SetTrigger("shoot");
                ShotGun.transform.position = spawnthebullet;
                ShotGun.transform.rotation = transform.rotation * Quaternion.Euler(90, 0, 0);
                ShotGun.Play();
                SFXBulletSound.PlayOneShot(Bulletsound, 0.2f);
                SFXBulletSound.PlayOneShot(BulletsoundRelode, 0.2f);
            }
            if (transform.position.x >= xRange)
            {
                transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
            }
            if (transform.position.x <= -xRange)
            {
                transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
            }
            if (transform.position.z >= zPRange)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y, zPRange);
            }
            if (transform.position.z <= zNRange)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y, zNRange);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Zombies") || collision.gameObject.CompareTag("bossZombie"))
        {
            Thezombie = collision.gameObject.GetComponent<MoveZombies>();
            if (Thezombie != null && Thezombie.isDead) return;
            if (Thezombie != null && Thezombie.zombieanimation != null) Thezombie.zombieanimation.SetTrigger("Attack");
            soldieranimation.SetBool("runFwd", false);
            soldieranimation.SetBool("runBwd", false);
            soldieranimation.SetBool("runRight", false);
            soldieranimation.SetBool("runLeft", false);
            if (SFXBulletSound != null) SFXBulletSound.PlayOneShot(ManScreem, 0.2f);
            if (BloodEffectSoldier != null)
            {
                BloodEffectSoldier.transform.position = transform.position + new Vector3(0, 2, 0);
                BloodEffectSoldier.Play();
            }
            numberofhearts -= 1;
            if (numberofhearts == 0)
            {
                soldieranimation.SetTrigger("die");
                isGamestart = false;
                SFXManSound.Stop();
                gameovertext.gameObject.SetActive(true);
                Restartbutton.gameObject.SetActive(true);
            }
            else
            {
                soldieranimation.SetTrigger("die");
                isGamestart = false;
                SFXManSound.Stop();
                    gamemanager.zombietouchesthesoldier();
            }
        }
    }
    public void Restart()
    {
        SceneManager.LoadScene("SampleScene");
    }
    GameObject CreateBullet()
    {
        GameObject objBullet = Instantiate(bullet);
        return objBullet;
    }
    void OnGetBullet(GameObject obj)
    {
        obj.SetActive(true);
    }
    void OnReleaseBullet(GameObject obj)
    {
        obj.SetActive(false);
    }
    void OnDestroyBullet(GameObject obj)
    {
        Destroy(obj);
    }
}
