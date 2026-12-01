using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    // Contains the images the tabs hold
    public Image[] tabImages;

    // Contains the pages inside each tab
    public GameObject[] pages;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Activate the first tab in the menu
        ActivateTab(0);
    }

    // Activates the tab that is selected
    public void ActivateTab(int tabNo)
    {
        // Go through each tab and disable the ones that weren't selected
        for (int i = 0; i < pages.Length; i += 1)
        {
            pages[i].SetActive(false);
            tabImages[i].color = Color.grey;
        }
        // Activate the tab that was selected
        pages[tabNo].SetActive(true);
        tabImages[tabNo].color = Color.white;
    }
}
