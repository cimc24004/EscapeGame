using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
[ExecuteAlways]
public class TransParentChildRen : MonoBehaviour
{
    [Range(0,1)]
    public float Alpha;

    public enum AlphaChangeType{
        Image,
        SpriteRenderer,
        TileMap
    }

    public AlphaChangeType alpha_change_type;

    private void Update() {
        foreach(Transform t in this.gameObject.GetComponentsInChildren<Transform>()){
            if(alpha_change_type == AlphaChangeType.SpriteRenderer){
                SpriteRenderer sprite_render = t.GetComponent<SpriteRenderer>();
                if(sprite_render != null){
                    sprite_render.color = new Color(sprite_render.color.r, sprite_render.color.g, sprite_render.color.b, Alpha);
                }
            }else if(alpha_change_type == AlphaChangeType.Image){
                Image Image = t.GetComponent<Image>();
                if(Image != null){
                    Image.color = new Color(Image.color.r, Image.color.g, Image.color.b, Alpha);
                }
            }else if(alpha_change_type == AlphaChangeType.TileMap){
                Grid grid = t.GetComponent<Grid>();
                if(grid == null){
                    Tilemap Tilemap = t.GetComponent<Tilemap>();
                    if(Tilemap != null){
                        Tilemap.color = new Color(Tilemap.color.r, Tilemap.color.g, Tilemap.color.b, Alpha);              
                    }
                }
               
            }
        }
    }
}
