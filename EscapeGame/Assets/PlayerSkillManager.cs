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
        public SkillDetail(string description, bool permit)
        {
            this.skill_permit = permit;
            this.skill_description = description;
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
    public void SkillAdd(string skill_name, bool permit, string description)
    {
        SkillDetail skill_detail = new SkillDetail(description, permit);
        Skills.Add(skill_name, skill_detail);
    }
}
