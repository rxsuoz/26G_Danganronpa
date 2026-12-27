using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EmotionController : MonoBehaviour
{

    public static EmotionController Instance;

    [Header("등장 캐릭터 목록")]
    public CharacterData KimComge_Npc;
    public CharacterData KimMoa_Npc;
    public CharacterData KimYeji_Npc;
    public CharacterData KimJooho_Npc;
    public CharacterData KangJiwon_Npc;
    public CharacterData KangNakyung_Npc;
    public CharacterData NamGayoon_Npc;
    public CharacterData RyuSeoyoon_Npc;
    public CharacterData BaeYunchan_Npc;
    public CharacterData LeeHyunsoo_Npc;
    public CharacterData JeongGyeol_Npc;
    public CharacterData JooYeeun_Npc;
    public CharacterData JooHayeon_Npc;
    public CharacterData HyuncheolChoi_Npc;
    public CharacterData HanMinje_Npc;

    [Header("등장 NPC 목록")]
    public CharacterData TeacherYoungsooCho_Npc;
    public CharacterData Grandfather_Npc;

    public Image CharacterStanding;

    public CharacterData[] CharacterNpc;
    private CharacterData SetNpc;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
          //  DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator EmotionImageChange()
    {
         Debug.Log($"{SetNpc}");
        if (SetNpc == null || SetNpc.NPC_name == "나레이션" || SetNpc.NPC_name == "???" || SetNpc.NPC_name == "의문의 목소리")
        {
            CharacterStanding.gameObject.SetActive(false);
            StartCoroutine(NpcSetting());
            yield break;
        }
        else
        {
            CharacterStanding.gameObject.SetActive(true);

            if (StoryManager.instance.Nowexpression == "기본")
            {
                if (SetNpc.emotion[0] == null)
                {
                    yield break;
                }
                CharacterStanding.GetComponent<Image>().sprite = SetNpc.emotion[0];
            }
            else if (StoryManager.instance.Nowexpression == "화")
            {
                if (SetNpc.emotion[1] == null)
                {
                    yield break;
                }
                CharacterStanding.GetComponent<Image>().sprite = SetNpc.emotion[1];

            }
            else if (StoryManager.instance.Nowexpression == "고민")
            {
                if (SetNpc.emotion[2] == null)
                {
                    yield break;
                }
                CharacterStanding.GetComponent<Image>().sprite = SetNpc.emotion[2];
            }
            else if (StoryManager.instance.Nowexpression == "경악")
            {
                if (SetNpc.emotion[3] == null)
                {
                    yield break;
                }
                CharacterStanding.GetComponent<Image>().sprite = SetNpc.emotion[3];
            }
            else if (StoryManager.instance.Nowexpression == "특별")
            {
                if (SetNpc.emotion[4] == null)
                {
                    yield break;
                }
                CharacterStanding.GetComponent<Image>().sprite = SetNpc.emotion[4];
            }
            Debug.Log($"{SetNpc.emotion[0]}");
           SetNpcReset();
        }
    }

    public void SetNpcReset()
    {
        SetNpc = null;
    }
    public IEnumerator NpcSetting()
    {
        for(int i = 0; i < CharacterNpc.Length; i++)
        { 
            if (CharacterNpc[i] == null)
            {
                continue;
            }
            if(CharacterNpc[i].NPC_name == StoryManager.instance.nameText.text)
            {
                SetNpc = CharacterNpc[i];
            //    Debug.Log($"{SetNpc}");
             //   Debug.Log($"{CharacterNpc[i]}");
            }

            if (CharacterNpc[i].NPC_name == StoryManager.instance.nameText.text)
            {
                StartCoroutine(EmotionImageChange());
                yield break;
            }
        }
    }
}
