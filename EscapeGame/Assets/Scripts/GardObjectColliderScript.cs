using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GardObjectColliderScript : MonoBehaviour
{
    PlayerSwordManControllerScript player_controller_script;
    PlayerStatus player_status;
    GameObject Parent;
    public bool GardCollider;
    GameObject Boss;

    HitEffectActiveScript hit_effect_active_script;

    public GameObject TargetColliderObject;
    // Start is called before the first frame update
    void Start()
    {
        player_controller_script = GameObject.FindWithTag("Player").GetComponent<PlayerSwordManControllerScript>();
        player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        Parent = this.transform.parent.gameObject;
        SceneManager.sceneLoaded += SceneLoaded;
        this.gameObject.SetActive(false);
        Boss = GameObject.FindWithTag("Boss");;
        hit_effect_active_script = Parent.gameObject.GetComponent<HitEffectActiveScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(player_status == null){
            player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        }
        if(GardCollider){
        }
        
    }

    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (GameObject.FindWithTag("BossController") != null)
        {
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "AttackColliderObject")
        {
            Debug.Log("AttackColliderObjectにあたったGard");

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            GardCollider = false;
        }
        if(collision.gameObject.tag == "Boss")
        {
            GardCollider = false;
        }
        if (collision.gameObject.tag == "AttackColliderObject")
        {
            // TargetColliderObject = null;
            GardCollider = false;

        }
        if (collision.gameObject.tag == "Bullet")
        {
            GardCollider = false;
        }
    }


}
