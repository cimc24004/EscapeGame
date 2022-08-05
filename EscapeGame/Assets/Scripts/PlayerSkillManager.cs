using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class PlayerSkillManager : SerializedMonoBehaviour
{
    public class SkillDetail
    {
        public bool skill_permit;
        public string skill_description;
        public string player_animation_name;
        public SkillDetail(string description, bool permit, string animation_name)
        {
            this.skill_permit = permit;
            this.skill_description = description;
            this.player_animation_name = animation_name;
        }
    }
    public Dictionary<string, SkillDetail> Skills;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void SkillAdd(string skill_name, bool permit, string description, string player_animation_name)
    {
        SkillDetail skill_detail = new SkillDetail(description, permit, player_animation_name);
        Skills.Add(skill_name, skill_detail);
    }
    public bool SkillCheck(string skill_name)
    {
        Debug.Log("SkillCheck----------------------void");
        //スキルを使用できるか。
        if (Skills.ContainsKey(skill_name))
        {
            Debug.Log("SkillKeyを発見-----");
            if (Skills[skill_name].skill_permit == true)
            {
                Debug.Log("SkillCheckTrue-----");
                return true;
            }
        }
        return false;
    }
}
