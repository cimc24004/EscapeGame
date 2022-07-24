using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Sirenix.OdinInspector;
public class BookUI : SerializedMonoBehaviour
{
    public class TextWithMessage
    {
        public Text TextUI;
        [TextArea]
        public string Message;
    }
    private GameObject Player;
    private CharactorMovePermit player_move_permit;
    [Header("本のページをめくるイベントを発生させるか デフォルトはTrue")]
    public bool BookEventMode = true;

    [ShowIf("BookEventMode", true)]
    public UnityEvent OpenEvent;
    [ShowIf("BookEventMode", true)]
    public UnityEvent CloseEvent;
    [ShowIf("BookEventMode", true)]
    public UnityEvent PageChangeEvent;
    [ShowIf("BookEventMode", true)]
    public UnityEvent LastPageEvent;
    [ShowIf("BookEventMode", true)]
    public UnityEvent FirstPageEvent;
    [ShowIf("BookEventMode", true)]
    public Dictionary<int, List<TextWithMessage>> TextsUIWithMessage;
    [ShowIf("BookEventMode", true)]
    public int CurrentPage = 0;

    private AudioSource AudioSource;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        AudioSource = this.gameObject.GetComponent<AudioSource>();
        PageChangeEvent.AddListener(AudioSource.Play);
        Debug.Log("TextsUIWithMessage: " + TextsUIWithMessage.Count);
        if (BookEventMode)
        {
            WriteToPage();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Open()
    {
        OpenEvent.Invoke();
    }
    public void Close()
    {
        CloseEvent.Invoke();
    }
    [Button]
    public void PageChange()
    {
        if (TextsUIWithMessage.Count > CurrentPage + 1)
        {
            CurrentPage++;
            if (CurrentPage == 0)
            {
                FirstPageEvent.Invoke();
            }
            else if (CurrentPage == TextsUIWithMessage.Count)
            {
                LastPageEvent.Invoke();
            }
            WriteToPage();
            PageChangeEvent.Invoke();
        }
    }
    public void WriteToPage()
    {
        List<TextWithMessage> ui_with_messages = TextsUIWithMessage[CurrentPage];
        ui_with_messages[0].TextUI.text = ui_with_messages[0].Message;
        ui_with_messages[1].TextUI.text = ui_with_messages[1].Message;
    }
}
