using UnityEngine;
using UnityEngine.Pool;
using System.Collections;
public class MoveZombies : MonoBehaviour
{
    private Collider zombiecollider;
    private Rigidbody zombierigidbody;
    public bool isDead = false;
    private float TimeZombieDie = 1.5f;
    public Animator zombieanimation;
    private MoveSoldier movethegame;
    private GameObject soldier;
    public float zombieSpeed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private void Awake()
    {
        zombieanimation = GetComponent<Animator>();
        soldier = GameObject.Find("Soldier");
        movethegame = FindFirstObjectByType<MoveSoldier>();
        zombierigidbody = GetComponent<Rigidbody>();
        zombiecollider = GetComponent<Collider>();
    }
    private void OnEnable()
    {
        isDead = false;
        SpawnZombies spawner = FindFirstObjectByType<SpawnZombies>();
        if (spawner != null) zombieSpeed = spawner.CurrentZombieSpeed;
        if (spawner.numberofWaves == 5) zombieSpeed = 10f;
        if (zombiecollider != null)
        {
            zombierigidbody.useGravity = true;
            zombiecollider.isTrigger = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (movethegame.isGamestart && !isDead)
        {
            zombieanimation.SetFloat("MoveSpeed", 1);
            Vector3 Direction = (soldier.transform.position - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(Direction);
            transform.Translate(Direction * zombieSpeed * Time.deltaTime, Space.World);
        }
    }
    public void Die(ObjectPool<GameObject> pool)
    {
        isDead = true;
        zombierigidbody.useGravity = false;
        zombiecollider.isTrigger = true;
        zombieanimation.SetTrigger("Dead");
        StartCoroutine(ReleaseAfter(pool));
    }
    IEnumerator ReleaseAfter(ObjectPool<GameObject> pool)
    {
        yield return new WaitForSeconds(TimeZombieDie);
        pool.Release(gameObject);
    }
}
