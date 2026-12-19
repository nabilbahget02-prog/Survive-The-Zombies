using UnityEngine;
using UnityEngine.Pool;
using System.Collections;
using System.Runtime.CompilerServices;
public class MoveDestroyBullet : MonoBehaviour
{
    public AudioClip[] ZombieHurtclip;
    private ParticleSystem BloodEffect;
    private ObjectPool<GameObject> bulletpool;
    private ObjectPool<GameObject> zombiepool;
    private float speed = 10f;
    private int xRange = 35, zPRange = 25, zNRange = -32;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BloodEffect = GameObject.Find("BloodParent").transform.Find("Blood_Effect").GetComponent<ParticleSystem>();
    }

    void OnEnable()
    {
        zombiepool = FindFirstObjectByType<SpawnZombies>().Zombiepool;
    }
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime); 

        if (transform.position.x >= xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
            bulletpool.Release(gameObject);
        }
        if (transform.position.x <= -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
            bulletpool.Release(gameObject);
        }
        if (transform.position.z >= zPRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zPRange);
            bulletpool.Release(gameObject);
        }
        if (transform.position.z <= zNRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zNRange);
            bulletpool.Release(gameObject);
        }
    }
    public void SetBulletpool(ObjectPool<GameObject> p)
    {
        bulletpool = p;
    }
    private void OnTriggerEnter(Collider other)
    {
        
        if (!gameObject.activeSelf) return;
        
        if (other.gameObject.CompareTag("Zombies"))
        {
            MoveZombies zz = other.GetComponent<MoveZombies>();
            if (zz.isDead) return;
            Vector3 hitpoint = other.ClosestPoint(transform.position);
            hitpoint.y += 1f;
            BloodEffect.transform.position = hitpoint;
            BloodEffect.Play();
            int index = Random.Range(0,ZombieHurtclip.Length);
            AudioSource.PlayClipAtPoint(ZombieHurtclip[index], Camera.main.transform.position, 0.7f);
            zz.Die(zombiepool);
            bulletpool.Release(gameObject);
        }
        if (other.gameObject.CompareTag("bossZombie"))
        {
            if (other.GetComponent<MoveZombies>().isDead) return;
            other.GetComponent<BossHealthandDeath>().TakeDamage();
            int index = Random.Range(0, ZombieHurtclip.Length);
            AudioSource.PlayClipAtPoint(ZombieHurtclip[index], Camera.main.transform.position, 0.7f);
            bulletpool.Release(gameObject);
        }
    }
}

