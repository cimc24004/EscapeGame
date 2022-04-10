using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class SkeletonKingBossMagicController : SerializedMonoBehaviour
{
    public GameObject Magic2Prefab;
    public GameObject Magic2CreatePositionObject;

    public GameObject MagicSwordObject;
    public GameObject MagicSwordCreatePositionRandomObject;
    SkeletonKingBossControllerScript skeleton_king_boss_controller;
    public enum MagicSwordShape{
        Circie,
        None,
        
    }
    // Start is called before the first frame update
    void Start()
    {
        skeleton_king_boss_controller = this.gameObject.GetComponent<SkeletonKingBossControllerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator Magic2(float createTime, float position, int CreateCount ,  float Duration){
        for(int i = 0; i < CreateCount; i++){
            yield return new WaitForSeconds(createTime);
            Instantiate(Magic2Prefab, new Vector2(Magic2CreatePositionObject.transform.position.x + (i * position * Duration) * this.transform.localScale.x, this.transform.position.y), Quaternion.identity);
        }
        skeleton_king_boss_controller.MagicGo2 = false;
    }
    [Button]
    public IEnumerator MagicSword(float createTime, MagicSwordShape magic_sword_shape, int CreateCount){
        for(int i = 0; i < CreateCount; i++){
            Debug.Log(MagicSwordObject);
            Vector2 TargetPosition = new Vector2(MagicSwordCreatePositionRandomObject.transform.position.x + i * this.transform.localScale.x, MagicSwordCreatePositionRandomObject.transform.position.y + i / 3);

            yield return new WaitForSeconds(createTime);
            Instantiate(MagicSwordObject, TargetPosition, Quaternion.identity);
        }
    }
}
