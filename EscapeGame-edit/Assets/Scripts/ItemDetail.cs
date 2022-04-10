using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ItemDetail : MonoBehaviour
{
    public Text DescriptionTextUI;
    public Text ItemNameTextUI;

    public Image ItemIconImageUI;

    Image MineImage;


    public GameObject items;

    ScrollRect scroll_rect;
    PanelInItems panel_in_items;

    SelectorManagerScript SelectorManagerScript;

    float ImageHeight;

    RectTransform rect_transform;

    RectTransform items_rect;

    GameObject BuyCheck;

    BuyCheckScript buy_check_script;

    public ItemList MineItemList;
    float SelectNowToBefore = 1;

    Selectable my_selectable;
    
    // Start is called before the first frame update
    void Start()
    {
        panel_in_items = items.GetComponent<PanelInItems>();
        scroll_rect = items.gameObject.GetComponent<ScrollRect>();
        MineImage = this.gameObject.GetComponent<Image>();
        rect_transform = this.gameObject.GetComponent<RectTransform>();
        items_rect = items.GetComponent<RectTransform>();
        ImageHeight = RectTransformExt.GetHeight(rect_transform);
        SelectorManagerScript = SelectorManagerScript.instance;

        BuyCheck = panel_in_items.ItemBuyUI;
        buy_check_script = BuyCheck.GetComponent<BuyCheckScript>();
        SelectorManagerScript = GameObject.FindWithTag("SelectorManager").GetComponent<SelectorManagerScript>();
        my_selectable = this.gameObject.GetComponent<Selectable>();

    }

    // Update is called once per frame
    void Update()
    {
        if(SelectorManagerScript == null){
        }
    }

    public void OnSelect(){
        GameObject SelectNow = this.gameObject;
        GameObject BeforeSelect = null;
        int ChildrenCount = 0;
        if(items.transform.childCount != 0){
            ChildrenCount = items.transform.childCount - 1;
        }
        if(SelectorManagerScript.SelectObjectsHistory.Count != 0){
            BeforeSelect = SelectorManagerScript.SelectObjectsHistory[SelectorManagerScript.SelectObjectsHistory.Count - 1];
            if(BeforeSelect != null){
                SelectNowToBefore = SelectNow.transform.position.y - BeforeSelect.transform.position.y;
            }

            float Duration = 0;
            if(SelectNowToBefore > 0){
                Duration = 1;
            }else if(SelectNowToBefore < 0){
                Duration = -1;
            }
            Debug.Log("ImageHeiught: " + ImageHeight);
            // scroll_rect.verticalNormalizedPosition += Duration * ImageHeight * 0.01f / (ChildrenCount);
            Debug.Log("どのくらい進んだらいい？: " + ImageHeight / RectTransformExt.GetHeight(items_rect));
            scroll_rect.verticalNormalizedPosition += Duration * ImageHeight / RectTransformExt.GetHeight(items_rect);

        }

        //     Debug.Log("SelectGOGOGO: " + (SelectNow.transform.position.y - this.transform.position.y));
        //     if(BeforeSelect.transform.position.y - this.transform.position.y > 0){
        //         items.transform.position = new Vector2(items.transform.position.x, this.transform.position.y * 2.5f *  -1f);
        //     }else if(BeforeSelect.transform.position.y - this.transform.position.y < 0){
        //         items.transform.position = new Vector2(items.transform.position.x, this.transform.position.y * 2.5f *  -1f);
        //     }

        //         // items.transform.position = new Vector2(items.transform.position.x, (BeforeSelect.transform.position.y - this.transform.position.y) * 2f *  -1f);

    }

    public void InitSetUI(){
        ItemIconImageUI.sprite = MineItemList.ItemIcon;
        ItemNameTextUI.text = MineItemList.ItemName;
        DescriptionTextUI.text = MineItemList.ItemDescription;
        //?????
        if(this.transform.GetSiblingIndex() == 1){
            //自分が2番目だったら
            
            //一番上のオブジェクトを取得
            GameObject TargetObject = items.transform.GetChild(0).gameObject;
            Selectable TargetSelectable = TargetObject.GetComponent<Selectable>();
            Navigation TargetNavigation = TargetSelectable.navigation;
            
            //一番上だったら上にセレクトしないようにする。
            TargetNavigation.mode = Navigation.Mode.Explicit;

            TargetNavigation.selectOnDown = this.gameObject.GetComponent<Selectable>();

            TargetSelectable.navigation = TargetNavigation;
        }
    }

    public void BuyCheckGO(){
        BuyCheck.SetActive(true);
        buy_check_script.Enter(MineItemList);
    }

    
}
