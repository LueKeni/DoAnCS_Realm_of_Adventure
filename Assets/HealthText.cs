using TMPro;
using UnityEngine;

public class HealthText : MonoBehaviour
{
    public float TimeToLive = 0.5f;
    public float floatspeed = 30f;
    public Vector3 floatDirection = new Vector3(0, 1, 0);
    public Vector3 offset = new Vector3(0, 0.2f, 0);  // Offset chữ hiển thị so với vị trí nhân vật
    public TextMeshProUGUI textMesh;

    RectTransform rTransform;
    Color startingColor;
    float timeElapsed = 0.0f;

    public Transform followTarget; // Vị trí nhân vật để theo dõi

    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        startingColor = textMesh.color;
        rTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        timeElapsed += Time.deltaTime;

        if (followTarget != null)
        {
            Vector3 worldPosition = followTarget.position + offset;
            rTransform.position = Camera.main.WorldToScreenPoint(worldPosition);
        }

        // Bay lên theo hướng floatDirection
        rTransform.position += floatDirection * floatspeed * Time.deltaTime;

        // Dần mờ dần trong suốt thời gian TimeToLive
        float alpha = Mathf.Lerp(1f, 0f, timeElapsed / TimeToLive);
        textMesh.color = new Color(startingColor.r, startingColor.g, startingColor.b, alpha);

        if (timeElapsed >= TimeToLive)
        {
            Destroy(gameObject);
        }
    }
}
