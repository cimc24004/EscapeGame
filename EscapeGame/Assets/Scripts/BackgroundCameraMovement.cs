using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class BackgroundCameraMovement : SerializedMonoBehaviour
{
    public bool MovingPermit;
    public float speed;
    public float x;
    public float y;

    public Vector3 MoveMaxPermit;
    public Vector3 MoveMinPermit;

    public Vector3 InitPosition;

    Camera MainCamera;
    
    GameObject Player;

    public float rate;

    public float Range;

    public GameObject TargetBackGround;

    StageControllerScript stage_controller_script;

    Vector3 PositionEndPlayer;

    Vector3 PositionStartPlayer;


    public Dictionary<string, Vector2> MaxPositionChangeValue;

    public Dictionary<string, Vector2> MinPositionChangeValue;

    public Dictionary<string, Vector2> InitPositionChangeValue;

    // Start is called before the first frame update
    void Start()
    {
        InitPosition = this.transform.position;

        MainCamera = Camera.main;

        Player = GameObject.FindWithTag("Player");

        float MaxRangeX = Mathf.Abs(MoveMaxPermit.x - InitPosition.x);
        float MinRangeX = Mathf.Abs(MoveMinPermit.x) - Mathf.Abs(InitPosition.x);
        Range = MaxRangeX + MinRangeX;
        stage_controller_script = GameObject.FindWithTag("StageController").GetComponent<StageControllerScript>();
        PositionEndPlayer = stage_controller_script.PlayerEndPosition;
        PositionStartPlayer = stage_controller_script.PlayerStartPosition;
    }


    // Update is called once per frame


    private void FixedUpdate()
    {
        if(!MovingPermit){
            return;
        }
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        
        float PlayerPositionRangeX = PositionStartPlayer.x - PositionEndPlayer.x;

        float CurrentPlayerPositionXToEnd = (PositionEndPlayer.x - Player.transform.position.x) / PlayerPositionRangeX;

        CurrentPlayerPositionXToEnd = 1 - (CurrentPlayerPositionXToEnd);

        float CameraMoveX = (InitPosition.x - MoveMaxPermit.x) * CurrentPlayerPositionXToEnd;
        CameraMoveX = InitPosition.x - CameraMoveX;

        this.transform.position = new Vector3(CameraMoveX,this.transform.position.y, -10);

      //�v���C���[�̌��݈ʒu�����i�G���A�̎c�芄���𒲂ׂ�
        float pEndX = PositionEndPlayer.x - PositionStartPlayer.x;
        float currentPlayerPosition = (PositionEndPlayer.x - Player.transform.position.x) / pEndX;
        currentPlayerPosition = 1 - currentPlayerPosition;
        //�v���C���[�̈ʒu�ɍ��킹�Č�i�J�����̈ʒu����
        float cameraDiff = (InitPosition.x - MoveMaxPermit.x) * currentPlayerPosition;
        cameraDiff = InitPosition.x - cameraDiff;
        
        transform.position = new Vector3(cameraDiff, this.transform.position.y, -10);
        
        // float cameraDiff = InitPosition.x + 


        // if (MoveMaxPermit.x <= this.transform.position.x)
        // {
        //     //MAX����͂ݏo����
        //     this.transform.position = InitPosition;
        // }
        // if(MoveMinPermit.x >= this.transform.position.x)
        // {
        //     this.transform.position = InitPosition;
        // }


    }

    public void MaxChangeWithDictionaryKey(string DictionaryKey){
        MoveMaxPermit = MaxPositionChangeValue[DictionaryKey];

    }

    public void MinChangeWithDictionaryKey(string DictionaryKey){
        MoveMinPermit = MinPositionChangeValue[DictionaryKey];
    }

    public void InitPositionChangeWithDictionaryKey(string DictionaryKey){
        InitPosition = InitPositionChangeValue[DictionaryKey];
    }
}
