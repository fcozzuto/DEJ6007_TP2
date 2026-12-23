using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuButtonHoverSound : MonoBehaviour, IPointerEnterHandler
{
    private Button button;

    // Caches the button used to check whether hover feedback is allowed.
    private void Awake()
    {
        button = GetComponent<Button>();
    }

    // Plays hover feedback only when the button can be used.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.IsInteractable())
            MenuAudio.Instance?.PlayHover();
    }
}