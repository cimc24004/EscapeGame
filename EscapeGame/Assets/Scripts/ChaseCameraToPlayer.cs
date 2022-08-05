using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class ChaseCameraToPlayer : SerializedMonoBehaviour
{
    public float smoothing;
    public GameObject Target;

    public bool ChaseMode = true;

    private bool once = false;

    PlayerSwordManControllerScript player_controller_script;

    public Vector2 MaxPosition;
    public Vector2 MinPosition;

    Vector2 MyPosition;

    public bool PermitMove = true;

    public Dictionary<string, Vector2> MaxPositionChangeValue;

    public Dictionary<string, Vector2> MinPositionChangeValue;
    // Start is called before the first frame update
    void Start()
    {
        if(Target == null){
            Target = GameObject.FindWithTag("Player");
        }
        if(MaxPosition.x == 0 && MaxPosition.y == 0 && MinPosition.x == 0 && MinPosition.y == 0){
            Debug.LogWarning("MaxPosition MinPositionが0です。 By ChaseCameraToPlayerScript. ");
        }
    }

    // Update is called once per frame

    private void Update() {
        if(Target == null){
            Target = GameObject.FindWithTag("Player");
        }
        MyPosition = new Vector2(this.transform.position.x, this.transform.position.y);
    }
    void LateUpdate()
    {
        if(PermitMove){
            Vector3 TargetTransform = new Vector3(Target.transform.position.x, Target.transform.position.y + 2.3f, transform.position.z);
            // TargetTransform.y = Mathf.Clamp(TargetTransform.x, MinPosition.x, MinPosition.y);
            if(MaxPosition.x != 0 && MaxPosition.y != 0 && MinPosition.x != 0 && MinPosition.y != 0){
                TargetTransform.x = Mathf.Clamp(TargetTransform.x, MinPosition.x, MaxPosition.x);
                TargetTransform.y = Mathf.Clamp(TargetTransform.y, MinPosition.y, MaxPosition.y);
            }
            if(Target == null)
            {
                Target = GameObject.FindWithTag("Player");
            }
            if (ChaseMode && Target != null)
            {
                this.gameObject.transform.position = Vector3.Lerp(transform.position, TargetTransform, smoothing);

            }
        }

    }
    public void MaxCameraPositionChange(string ChangeVector)
    {
        string[] vector = ChangeVector.Split(" ");
        float x = vector[0] == "same" ? this.MaxPosition.x : float.Parse(vector[0]);
        float y = vector[1] == "same" ? this.MaxPosition.y : float.Parse(vector[1]);
        Vector2 target_vector = new Vector2(x, y);
        this.MaxPosition = target_vector;
    }
    public void MinCameraPositionChange(string ChangeVector)
    {
        string[] vector = ChangeVector.Split(" ");

        float x = vector[0] == "same" ? this.MinPosition.x : float.Parse(vector[0]);
        float y = vector[1] == "same" ? this.MinPosition.y : float.Parse(vector[1]);

        Vector2 target_vector = new Vector2(x, y);
        this.MinPosition = target_vector;
    }
}
