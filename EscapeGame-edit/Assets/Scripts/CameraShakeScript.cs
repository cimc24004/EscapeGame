using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShakeScript : MonoBehaviour
{
    public bool ShakingNow;

    public bool ShakingStart;

    public float magnitude;
    public float duration;

    public bool Shaking;
    float elapsedTime = 0;
    bool once;
    Vector3 DefaultPos;

    public bool ShakingPermit;
    private void Start() {
        if(ShakingStart){
            StartCoroutine(Shake(duration, magnitude));
        }
        DefaultPos = this.transform.position;
    }

    void Update()
    {
    }

    public IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 originalPos = this.transform.position;
        float elapsedTime = 0;
        while(elapsedTime < duration)
        {
            float xOffset = Random.Range(-0.5f, 0.5f) * magnitude;
            float yOffset = Random.Range(-0.5f, 0.5f) * magnitude;

            transform.position = new Vector3(originalPos.x + xOffset, originalPos.y + yOffset, originalPos.z);
            elapsedTime += Time.deltaTime;
            ShakingNow = true;
            yield return null;
        }
        if(elapsedTime > duration)
        {
            ShakingNow = false;
        }
        transform.position = originalPos;
    }
}
