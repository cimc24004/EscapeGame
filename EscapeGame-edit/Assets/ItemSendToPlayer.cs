using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSendToPlayer : MonoBehaviour
{
    public ItemList item_list;
    public int item_count;
    public int TargetIndex;
    private GameObject Player;
    private Belongings player_belongings;
    private ScenarioEvent scenario_event;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_belongings = Player.GetComponent<Belongings>();
        scenario_event = this.gameObject.GetComponent<ScenarioEvent>();
        scenario_event.ReplaceScenarioOne("#{itemName}", item_list.ItemName, TargetIndex);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SendToPlayerItem()
    {
        if(scenario_event != null)
        {
            player_belongings.ItemAdd(item_list, item_count);
        }
    }
}
