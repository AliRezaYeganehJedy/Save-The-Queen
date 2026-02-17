using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : BaseEnemy
{
    public float speed = 3f;
    private Vector3 target;
    private bool hasTarget = false;
    private Vector3 direction;
    private float stopDistanse;
    private bool reachedTarget = false;
    private SpriteRenderer sr;
    public int damage = 5;
    public float attackRate = 15f;
    public int scoreValue = 2;
    private Health targetHealth;
    private Coroutine attackRoutine = null ;
    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = Random.Range(0, 50);
            if (transform.position.x > target.x) sr.flipX = true;
            else sr.flipX = false;
        }
    }
    public override void SetTarget(Vector3 t,Health health)
    {
        target = t;
        hasTarget = true;
        targetHealth = health;
        direction = (target - transform.position).normalized;
        stopDistanse = Random.Range(0f,1f);
    }
    // Update is called once per frame
    void Update()
    {
        if(!hasTarget) return;
        float distance = Mathf.Abs(target.x - transform.position.x);
        if (distance <= stopDistanse)
        {

            reachedTarget = true;
            //if (attackRoutine == null) attackRoutine = StartCoroutine(Attack());
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
        if (!reachedTarget)
        {
            float newX = Mathf.MoveTowards(transform.position.x,target.x, speed*Time.deltaTime);
            transform.position = new Vector3(newX,transform.position.y,transform.position.z);
        }
    }
  

    public override void Die()
    {
        ScoreManager.Instance.AddScore(scoreValue);
        GetComponent<Collider2D>().enabled = false;
        enabled = false;
        Destroy(gameObject);
    }

}
