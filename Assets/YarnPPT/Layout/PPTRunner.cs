using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;
using Yarn.Unity.Attributes;


public class PPTRunner : MonoBehaviour
{
    public static PPTRunner Instance;

    public YarnProject Project;
    [SerializeField] private string StartNode;

    [SerializeField] private InputAction AdvanceAction;

    [Header("Scene Refs")]
    [SerializeField] private DialogueRunner Runner;
    [SerializeField] private PPTPresenter Presenter;

    //local state
    private bool clearOnInput;
    
    private void Awake()
    {
        Instance = this;
        AdvanceAction.Enable();
        AdvanceAction.performed += AdvanceActionCallback;
        Runner.onNodeComplete.AddListener(YarnNodeComplete);
        Runner.onNodeStart.AddListener(YarnNodeStart);

        Runner.StartDialogue(StartNode);
    }

    private void AdvanceActionCallback(InputAction.CallbackContext ctx)
    {
        if (clearOnInput)
        {
            clearOnInput = false;
            Presenter.Clear();
        }
        Presenter.Wait = false;
    }

    private void YarnNodeComplete(string newNode)
    {
        MarkWaitForInput();
        clearOnInput = true;
    }

    public void MarkWaitForInput()
    {
        Presenter.Wait = true;
    }

    public void MarkWaitOnLine(bool newVal)
    {
        Presenter.WaitEveryLine = newVal;
    }

    private void YarnNodeStart(string newNode)
    {
        Dictionary<string, string> headers = new(Runner.Dialogue.GetHeaders(newNode));
        if (headers.TryGetValue("layout", out var layout))
        {
            Debug.Log($"Layout type: {layout}");
            switch (layout)
            {
                case "title":
                    Presenter.SetContentType(SlideType.Title);
                    break;
                case "content":
                    Presenter.SetContentType(SlideType.Content);
                    break;
                case "image_progression":
                    Presenter.SetContentType(SlideType.Image);
                    break;
            }
        }
        else
        {
            Presenter.SetContentType(SlideType.Title);
        }

        if (headers.TryGetValue("wrap", out var wrap)
            && wrap == "no-wrap")
        {
            Presenter.SetNextSlideWrap(false);
        }
        else
        {
            Presenter.SetNextSlideWrap(true);
        }
    }
}
