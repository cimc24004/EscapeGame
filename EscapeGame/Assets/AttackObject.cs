using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackObject : MonoBehaviour
{
    public bool CanBeParried = false;
    public bool Collider = false;
    public float Attack;
    public List<string> TargetTagNames;
    public List<GameObject> CollideredGameObjects;
    public bool ColliderAttackOnce = true;
    private bool ColliderAttackOncePrivate = false;
    private PlayerStatus player_status;
    private EnemyStatus enemy_status;
    public GameObject ParentEnemyOrBossGameObject;
    private BossStatus boss_status;
    private GameObject my_object = null;
    // Start is called before the first frame update
    void Start()
    {
        player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Collider)
        {
            if (!ColliderAttackOnce)
            {
                if (CollideredGameObjects[0].gameObject.tag == "Player")
                {
                    if (CanBeParried)
                    {
                        my_object = ParentEnemyOrBossGameObject;
                    }
                    player_status.Attacked(Attack, my_object);
                }
                else
                {
                    foreach (GameObject g in CollideredGameObjects)
                    {
                        if (g.gameObject.tag == "Enemy")
                        {
                            enemy_status = g.GetComponent<EnemyStatus>();
                            enemy_status.Attacked(Attack);
                        }
                        else if (g.gameObject.tag == "Boss")
                        {
                            boss_status = g.GetComponent<BossStatus>();
                            boss_status.Attacked(Attack);
                        }
                    }
                }
            }
            else
            {
                if (!ColliderAttackOncePrivate)
                {
                    if (CollideredGameObjects[0].gameObject.tag == "Player")
                    {
                        if (CanBeParried)
                        {
                            my_object = ParentEnemyOrBossGameObject;
                        }
                        player_status.Attacked(Attack, my_object);
                    }
                    else
                    {
                        foreach (GameObject g in CollideredGameObjects)
                        {
                            if (g.gameObject.tag == "Enemy")
                            {
                                enemy_status = g.GetComponent<EnemyStatus>();
                                enemy_status.Attacked(Attack);
                            }
                            else if (g.gameObject.tag == "Boss")
                            {
                                boss_status = g.GetComponent<BossStatus>();
                                boss_status.Attacked(Attack);
                            }
                        }
                    }
                    ColliderAttackOncePrivate = true;
                }

            }

        }
        else
        {
            CollideredGameObjects.Clear();
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(TargetTagNames.Contains(collision.gameObject.tag))
        {
            Collider = true;
            if (!CollideredGameObjects.Contains(collision.gameObject))
            {
                CollideredGameObjects.Add(collision.gameObject);
            }
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(TargetTagNames.Contains(collision.gameObject.tag))
        {
            Collider = false;
            ColliderAttackOncePrivate = false;
        }
    }
}
