using UnityEngine;
using UnityEngine.UI;

public class DisableGridLayoutAfterStart : MonoBehaviour
{
    void Start()
    {
        GridLayoutGroup grid = GetComponent<GridLayoutGroup>();

        if (grid != null)
        {
            grid.enabled = false;
        }
    }
}