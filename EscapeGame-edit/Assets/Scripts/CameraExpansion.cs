using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class CameraExpansion : MonoBehaviour
{
    public AnimationCurve curve;

    float CurveTime;

    Camera mine_camera;

    public float DefaultField;

    ChaseCameraToPlayer chasecamera_to_Player;
    // Start is called before the first frame update
    void Start()
    {
        mine_camera = this.gameObject.GetComponent<Camera>();
        DefaultField = mine_camera.fieldOfView;
        chasecamera_to_Player = mine_camera.GetComponent<ChaseCameraToPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FieldOfViewGO(string list_get){
        string[] list = list_get.Split(' ');
        float target_view = float.Parse(list[0]);
        float speed = float.Parse(list[1]);
        mine_camera.DOFieldOfView(target_view, speed).SetEase(Ease.Linear).SetLink(this.gameObject);

    }
    public Tweener ReturnFieldViewMainCamera(float target, float ViewSpeed, GameObject TargetObject, float targetMoveSpeed){

        return mine_camera.DOFieldOfView(target, ViewSpeed);
    }

    public void SimpleFieldView(float Target, float max, float min){
        // if(max > mine_camera.fieldOfView && min < mine_camera.fieldOfView){
            mine_camera.fieldOfView = Target;
        // }
    }
    private IEnumerator Curve(float count){
        for(int i = 0; i < count; i++){
            yield return new WaitForSeconds(0.3f);
            CurveTime += 0.3f;
            float value = curve.Evaluate(CurveTime);
            mine_camera.fieldOfView = value;
        }
    }
}
