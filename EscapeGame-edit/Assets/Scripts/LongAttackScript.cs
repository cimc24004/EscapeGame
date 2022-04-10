using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
public class LongAttackScript : SerializedMonoBehaviour
{
    public GameObject LongAttackObject;

    public UnityEvent LongAttackFunction;

    public GameObject LongAttackCreatePositionObject;

    public bool LongAttackGo;

    public float LongAttackSpeed;

    public Vector2 KnockPower;

    public float LongAttack;

    float EnemyToPlayer;

    int MinusOrPlusPlayer;

    GameObject Player;

    AudioSource audio_source;

    SoundsController sounds_controller;

    public bool SoundAttckExists;

    [ShowIf("SoundAttckExists")] public string SoundName;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        audio_source = this.gameObject.GetComponent<AudioSource>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        EnemyToPlayer = this.transform.position.x - Player.transform.position.x;
        if(EnemyToPlayer > 0){
            MinusOrPlusPlayer = -1;
        }else{
            MinusOrPlusPlayer = 1;
        }
    }

    public void LongAttackObjectCreate(){
        GameObject LongAttackPrefab = Instantiate(LongAttackObject, LongAttackCreatePositionObject.transform.position, this.transform.rotation);
        ArrowScript arrow_script = LongAttackPrefab.GetComponent<ArrowScript>();
        arrow_script.MyParent = this.gameObject;
        arrow_script.DurationThrow = MinusOrPlusPlayer;
        foreach(KeyValuePair<string, AudioClip> a in sounds_controller.audios){
            Debug.Log(a.Key);
            Debug.Log(a.Value);
        }
        if(SoundAttckExists && !string.IsNullOrWhiteSpace(SoundName)){
            audio_source.PlayOneShot(sounds_controller.audios[SoundName]);
        }
        arrow_script.SpeedSetAndGO(LongAttackSpeed, LongAttack, KnockPower);
    }
}
