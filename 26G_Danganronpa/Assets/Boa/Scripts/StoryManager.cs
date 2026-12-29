using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.UI;
using static UnityEditor.Rendering.MaterialUpgrader;

[Serializable]
public class StoryResponse
{
    public bool success;
    public string sheet;
    public int count;
    public StoryLine[] data;
}

[Serializable]
public class StoryLine
{
    public string character;
    public string dialogue;
    public string expression;
}
public class StoryManager : MonoBehaviour
{
    [Header("Google Apps Script")]
    [SerializeField] private string webAppUrl = "https://script.google.com/macros/s/AKfycbzLhoKTSVy-tPNhh6OCv5ACvzKwxInzP5Pr3AViraGac_rTfVonBT6mUQWKgn6YehNL/exec";
    [SerializeField] private string sheetName = "오프닝";

    public static StoryManager instance;
    public StoryLine[] storyLines;

    public TextMeshProUGUI dialogueText;
    private string MaxText;
    public TextMeshProUGUI nameText;

    private int storylineIndexnumber;
    public string Nowexpression;

    public float TextSpeed = 1f;
    public bool isSkip = false;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
            StoryIndexReset();
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        StartCoroutine(LoadStory());
        MaxText = "로딩중 . . .";
    }

    public void StoryIndexReset()
    {
        storylineIndexnumber = 0;
    }

    private IEnumerator LoadStory()
    {
        string url = webAppUrl + "?sheet=" + UnityWebRequest.EscapeURL(sheetName);

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("스토리 데이터 요청 실패: " + request.error);
                yield break;
            }

            string json = request.downloadHandler.text;

            StoryResponse response = JsonUtility.FromJson<StoryResponse>(json);

            if (response == null || !response.success)
            {
                Debug.LogError("스토리 데이터 처리에 실패했습니다.");
                yield break;
            }

            storyLines = response.data;

            Debug.Log("스토리 데이터 로드 성공!");
            Debug.Log("시트 이름: " + response.sheet);
            Debug.Log("총 대사 수: " + response.count);
        }
        if (storyLines != null)
        {
            StoryStart();
        }
    }

    public void StoryStart()
    {
        StopAllCoroutines();
        EmotionController.Instance.SetNpcReset();

        MaxText = storyLines[storylineIndexnumber].dialogue;
       // Debug.Log($"{MaxText}");
        Debug.Log($"{storyLines[storylineIndexnumber].dialogue}");
        if (storyLines[storylineIndexnumber].character == "나레이션")
        {
            nameText.text = "";
        }
        else
        {
            nameText.text = storyLines[storylineIndexnumber].character;
        }

        Nowexpression = storyLines[storylineIndexnumber].expression;
        StartCoroutine(EmotionController.Instance.EmotionImageChange());

            StartCoroutine(TypeLine(MaxText));
    }

    public void Update()
    {
        if (dialogueText.text == MaxText)
        {
            if (isSkip || Mouse.current.leftButton.wasPressedThisFrame)
            {
                storylineIndexnumber++;
                StoryStart();
            }
        }
        else if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            dialogueText.text = MaxText;
        }

    }
    public IEnumerator TypeLine(string line)
    {
        dialogueText.text = "";
      //  Debug.Log("Typing");

        foreach (char c in line)
        {
       //     Debug.Log($"전체 {line}");
       //     Debug.Log($"하나씩 추가중 {c}");
            if (MaxText == dialogueText.text)
            {
                yield break;
            }

            dialogueText.text += c;
            new WaitForSeconds(TextSpeed);
            yield return null; 
        }
    }
}
