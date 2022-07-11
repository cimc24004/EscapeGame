using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SimpleItemMenuScript : MonoBehaviour
{
    private ItemList item_list;
    private GameObject Player;
    private PlayerStatus player_status;
    public int ItemCount = 3;
    public Text ItemCountText;
    private AudioSource audio_source;
    public AudioClip use_clip;
    public AudioClip no_use_clip;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_status = Player.GetComponent<PlayerStatus>();
        audio_source = this.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        ItemCountText.text = $"Å~{ItemCount}";
    }
    public void ItemUse_1(Dictionary<string, float> status)
    {
        if (ItemCount > 0 && ItemCount <= 3)
        {
            audio_source.clip = use_clip;
            audio_source.Play();
            player_status.StatusSet(status);
            ItemCount--;
        }
        else
        {
            audio_source.clip = no_use_clip;
            audio_source.Play();
        }
    }
}
