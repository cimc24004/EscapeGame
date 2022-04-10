using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEditor;

[ExecuteAlways]
public class MaxOrMinCameraColliderScript : SerializedMonoBehaviour
{


    ChaseCameraToPlayer chase_camera_to_player;
    public enum Direction{
        X,
        Y
    }
    public class Right{
        public Vector2 MaxCameraPosition;
        public Vector2 MinCameraPosition;
    }
    public class Left{
        public Vector2 MaxCameraPosition;
        public Vector2 MinCameraPosition;
    }
    public class Top{
        public Vector2 MaxCameraPosition;
        public Vector2 MinCameraPosition;
    }
    public class Bottom{
        public Vector2 MaxCameraPosition;
        public Vector2 MinCameraPosition;
    }
    public Direction direction;
    [ShowIf("direction", Direction.X)]
    public Right right_position;
    [ShowIf("direction", Direction.X)]
    public Left left_position;
    [ShowIf("direction", Direction.Y)]
    public Top top_position;
    [ShowIf("direction", Direction.Y)]
    public Bottom bottom_position;
    public bool IntoMode = true;
    public Vector2 NowMaxPosition;
    public Vector2 NowMinPosition;
    public Camera Maincamera;
    public Vector3 MineToPlayer;
    private Vector3 HistoryIntoToPlayer;
    private PlayerProMove player_move_script;
    private Collider2D col;
    private GameObject Player;
    private GameObject GroundCheck;
    private int IntoDirection = default;

    [Button]
    public void ResetCamera(string name){
        if(name == "right_position"){
            right_position.MaxCameraPosition = NowMaxPosition;
            right_position.MinCameraPosition = NowMinPosition;
        }else if(name == "left_position"){
            left_position.MaxCameraPosition = NowMaxPosition;
            left_position.MinCameraPosition = NowMinPosition;
        }else if(name == "top_position"){
            top_position.MaxCameraPosition = NowMaxPosition;
            top_position.MinCameraPosition = NowMinPosition;
        }else if(name == "bottom_position"){
            bottom_position.MaxCameraPosition = NowMaxPosition;
            bottom_position.MinCameraPosition = NowMinPosition;
        }
    }
    [Button]
    public void ExChange(Direction _direction){
        if(_direction == Direction.X){
            Vector2 RightMax = right_position.MaxCameraPosition;
            Vector2 RightMin = right_position.MinCameraPosition;
            Vector2 LeftMax = left_position.MaxCameraPosition;
            Vector2 LeftMin = left_position.MinCameraPosition;

            right_position.MaxCameraPosition = LeftMax;
            right_position.MinCameraPosition = LeftMin;
            left_position.MaxCameraPosition = RightMax;
            left_position.MinCameraPosition = RightMin;
        }else if(_direction == Direction.Y){
            Vector2 TopMax = top_position.MaxCameraPosition;
            Vector2 TopMin = top_position.MinCameraPosition;
            Vector2 BottomMax = bottom_position.MaxCameraPosition;
            Vector2 BottomMin = bottom_position.MinCameraPosition;
            top_position.MaxCameraPosition = BottomMax;
            top_position.MinCameraPosition = BottomMin;
            bottom_position.MaxCameraPosition = TopMax;
            bottom_position.MinCameraPosition = TopMin;
        }
    }
    bool once;
    // Start is called before the first frame update
    void Start()
    {
        if(!once){
            if(Maincamera == null){
                Maincamera = Camera.main;
            }
            Player = GameObject.FindWithTag("Player");
            player_move_script = Player.gameObject.GetComponent<PlayerProMove>();
            col = this.gameObject.GetComponent<Collider2D>();
            chase_camera_to_player = Maincamera.GetComponent<ChaseCameraToPlayer>();
            NowMaxPosition = chase_camera_to_player.MaxPosition;
            NowMinPosition = chase_camera_to_player.MinPosition;
            GroundCheck = player_move_script.ground_check_script.gameObject;
            #if UNITY_EDITOR 
                if(!EditorApplication.isPlaying){
                    if(left_position.MaxCameraPosition == Vector2.zero || right_position.MaxCameraPosition == Vector2.zero){
                        left_position.MaxCameraPosition = NowMaxPosition;
                        right_position.MaxCameraPosition = NowMaxPosition;
                        top_position.MaxCameraPosition = NowMaxPosition;
                        bottom_position.MaxCameraPosition = NowMaxPosition;
                    }else if(left_position.MinCameraPosition == Vector2.zero || right_position.MinCameraPosition == Vector2.zero){
                        left_position.MinCameraPosition = NowMinPosition;
                        right_position.MinCameraPosition = NowMinPosition;
                        top_position.MaxCameraPosition = NowMaxPosition;
                        bottom_position.MaxCameraPosition = NowMaxPosition;
                    }
                }

            #endif
            once = true;
        }


    }

    // Update is called once per frame
    void Update()
    {

        if(col != null && Player != null && GroundCheck != null){
            MineToPlayer = new Vector2(col.bounds.center.x - Player.gameObject.transform.position.x, col.bounds.center.y - GroundCheck.transform.position.y);
        }

    }

    public void AwakingPosition(){
        chase_camera_to_player.MaxPosition = NowMaxPosition;
        chase_camera_to_player.MinPosition = NowMinPosition;
    }

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.tag == "Player"){
            if(Direction.X == direction){
                if((MineToPlayer.x > 0)){
                    chase_camera_to_player.MaxPosition = right_position.MaxCameraPosition;
                    chase_camera_to_player.MinPosition = right_position.MinCameraPosition;
                    IntoDirection = 1;
                    HistoryIntoToPlayer = new Vector3(1, 0, 0);
                }else if((MineToPlayer.x < 0)){
                    // AwakingPosition();
                    chase_camera_to_player.MaxPosition = left_position.MaxCameraPosition;
                    chase_camera_to_player.MinPosition = left_position.MinCameraPosition;
                    IntoDirection = -1;
                    HistoryIntoToPlayer = new Vector3(-1, 0, 0);
                }
            }else if(Direction.Y == direction){
                if(MineToPlayer.y > 0){
                    HistoryIntoToPlayer = new Vector3(0, 1, 0);
                }else if(MineToPlayer.y < 0){
                    HistoryIntoToPlayer = new Vector3(0, -1, 0);
                }
            }

            if(IntoMode){
                IntoEvent();
            }

        }
    }
    private  void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player" && !IntoMode){
            IntoEvent();
        }
    }

    private void IntoEvent(){
        if((HistoryIntoToPlayer.x > 0) && Direction.X == direction){
            chase_camera_to_player.MaxPosition = left_position.MaxCameraPosition;
            chase_camera_to_player.MinPosition = left_position.MinCameraPosition;
        }else if((HistoryIntoToPlayer.x < 0) && Direction.X == direction){
            chase_camera_to_player.MaxPosition = right_position.MaxCameraPosition;
            chase_camera_to_player.MinPosition = right_position.MinCameraPosition;
        }
        if(HistoryIntoToPlayer.y > 0 && Direction.Y == direction){
            chase_camera_to_player.MaxPosition = bottom_position.MaxCameraPosition;
            chase_camera_to_player.MinPosition = bottom_position.MinCameraPosition;
        }else if(HistoryIntoToPlayer.y < 0 && Direction.Y == direction){
            chase_camera_to_player.MaxPosition = top_position.MaxCameraPosition;
            chase_camera_to_player.MinPosition = top_position.MinCameraPosition;
        }
    }
}
