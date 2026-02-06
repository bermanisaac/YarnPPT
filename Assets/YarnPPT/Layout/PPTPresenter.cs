using System.Threading;
using System.Collections.Generic;
using UnityEngine;
using Yarn;
using Yarn.Unity;
using TMPro;
using UnityEngine.UI;
using System.Linq;


public enum SlideType
{
    Title,
    Content,
    Image
}

public class PPTPresenter : DialoguePresenterBase
{
    public bool Wait;
    public bool WaitEveryLine;
    public ImageCache Images;
    public SlideType SlideType;

    public SlideType NextSlideType;
    public bool NextSlideWrap;

    [Header("Scene Refs")]
    [SerializeField] private TMP_Text headerText;

    [SerializeField] private GameObject headerParent;
    [SerializeField] private GameObject titleParent;
    [SerializeField] private GameObject contentParent;
    [SerializeField] private GameObject imageParent;

    //layout: title
    [SerializeField] private TMP_Text h1;
    [SerializeField] private TMP_Text h2;
    [SerializeField] private TMP_Text h3;

    //layout: content
    [SerializeField] private TMP_Text contentText;
    [SerializeField] private Image rightImage;
    [SerializeField] private Image bottomImage;

    //layout: image_progression
    [SerializeField] private Image mainImage;

#nullable enable
    public void Clear()
    {
        headerText.text = "";
        h1.text = "";
        h2.text = "";
        h3.text = "";
        contentText.text = "";

        rightImage.sprite = null;
        rightImage.enabled = false;
        mainImage.sprite = null;
        mainImage.enabled = false;
        bottomImage.sprite = null;
        bottomImage.enabled = false;
    }

    public void SetContentType(SlideType type)
    {
        NextSlideType = type;
    }

    public void ApplyLayoutType()
    {
        if (SlideType == NextSlideType)
        {
            return;
        }

        SlideType = NextSlideType;
        switch(SlideType)
        {
            case SlideType.Title:
                headerParent.SetActive(false);
                contentParent.SetActive(false);
                imageParent.SetActive(false);
                titleParent.SetActive(true);
                break;
            case SlideType.Content:
                headerParent.SetActive(true);
                contentParent.SetActive(true);
                imageParent.SetActive(false);
                titleParent.SetActive(false);
                break;
            case SlideType.Image:
                headerParent.SetActive(true);
                contentParent.SetActive(false);
                imageParent.SetActive(true);
                titleParent.SetActive(false);
                break;
        }
    }

    public void SetNextSlideWrap(bool wrap)
    {
        NextSlideWrap = wrap;
    }

    public void ApplyContentTextWrap(bool wrap)
    {
        contentText.textWrappingMode = wrap ?
            TextWrappingModes.Normal :
            TextWrappingModes.NoWrap;
    }

    public override YarnTask OnDialogueStartedAsync()
    {
        Clear();
        return YarnTask.CompletedTask;
    }

    public override YarnTask OnDialogueCompleteAsync()
    {
        return YarnTask.CompletedTask;
    }

    public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        while (Wait)
        {
            await YarnTask.Yield();
        }

        ApplyLayoutType();
        ApplyContentTextWrap(NextSlideWrap);
        string text;

        if (line.Text.Text.Contains("*"))
        {
            text = line.Text.Text.Replace("* ", "•<indent=6%>") + "</indent>";
        }
        else
        {
            text = line.Text.Text;
        }
        text = text.Replace("\\n", "\n");

        if (line.Metadata.Contains("monospace"))
        {
            text = $"<font=\"MartianMono-Light SDF\">{text}</font>";
        }

        switch(SlideType)
        {
            case SlideType.Content:
                if (line.Metadata.Contains("blank"))
                {
                    contentText.text += "\n";
                    break;
                }

                if (line.Metadata.Contains("title"))
                {
                    headerText.text = text;
                }
                else
                {
                    contentText.text += text;
                    contentText.text += "\n";
                }

                if (line.Metadata.FirstOrDefault(s => s.StartsWith("image:")) is string imageTag
                    && Images.Sprites.TryGetValue(imageTag.Substring(6), out var sprite))
                {
                    rightImage.sprite = sprite;
                    rightImage.SetNativeSize();
                    rightImage.enabled = true;
                }

                if (line.Metadata.FirstOrDefault(s => s.StartsWith("bottomImage:")) is string imageTag2
                    && Images.Sprites.TryGetValue(imageTag2.Substring(12), out var sprite2))
                {
                    bottomImage.sprite = sprite2;
                    bottomImage.SetNativeSize();
                    bottomImage.enabled = true;
                }

                if (line.Metadata.Contains("image:none"))
                {
                    rightImage.sprite = null;
                    rightImage.enabled = false;

                    bottomImage.sprite = null;
                    bottomImage.enabled = false;
                }

                break;
            case SlideType.Title:
                if (line.Metadata.Contains("h1"))
                {
                    h1.text = text;
                }
                else if (line.Metadata.Contains("h2"))
                {
                    h2.text = text;
                }
                else if (line.Metadata.Contains("h3"))
                {
                    h3.text = text;
                }
                break;
            case SlideType.Image:
                if (line.Metadata.Contains("title"))
                {
                    headerText.text = text;
                }

                if (line.Metadata.FirstOrDefault(s => s.StartsWith("image:")) is string mainImageTag
                    && Images.Sprites.TryGetValue(mainImageTag.Substring(6), out var mainSprite))
                {
                    mainImage.sprite = mainSprite;
                    mainImage.SetNativeSize();
                    mainImage.enabled = true;
                }
                break;
        }

        if (WaitEveryLine)
        {
            Wait = true;
        }
    }

    public override YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken)
    {
        return null;
    }
}
