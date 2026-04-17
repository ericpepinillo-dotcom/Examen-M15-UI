using UnityEngine;

public class TestUIManager : MonoBehaviour
{

    public GameObject openButton;
    public GameObject testPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        openButton.SetActive(true);
        testPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenPanel()
    {
        openButton.SetActive(false);
        testPanel.SetActive(true);


    }

    public void ClosePanel()
    {
        openButton.SetActive(true);
        testPanel.SetActive(false);
    }
}
