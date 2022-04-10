using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySensorScript : MonoBehaviour
{
    FriendControllerScript friend_controller;

    public GameObject Friend;
    // Start is called before the first frame update
    void Start()
    {
        friend_controller = Friend.GetComponent<FriendControllerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay2D(Collider2D other) {
        if(other.gameObject.CompareTag("Enemy")){
            friend_controller.RandomAttack = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if(other.gameObject.CompareTag("Enemy")){
            friend_controller.RandomAttack = false;
        }
    }
}
