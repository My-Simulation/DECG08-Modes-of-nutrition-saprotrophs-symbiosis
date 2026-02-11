using UnityEngine;
using UnityEngine.UI;

public class TipsManager : MonoBehaviour
{
    public static TipsManager instance;
    private void Awake()
    {
        instance = this;
    }

    public Image[] AllTipsLabelImages;
    public Sprite DefaultSprite;
    public Sprite HighlightSprite;

    public void ResetAllLabels()
    {
        foreach (var i in AllTipsLabelImages)
        {
            i.sprite = DefaultSprite;

            Focus focus = i.transform.parent.GetComponent<Focus>();
            if (focus != null)
            {
                focus.ResetToGrey();
            }
        }
    }

    public void SetThisActive(Image image)
    {
        image.sprite = HighlightSprite;

        Focus focus = image.transform.parent.GetComponent<Focus>();
        if (focus != null)
        {
            focus.SetToCyan();
        }
    }
}