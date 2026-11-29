
using UnityEngine;

public class MathTrafficShaderController : MonoBehaviour
{
    [Header("Traffic Light Renderers")]
    public Renderer leftTrafficLight;
    public Renderer rightTrafficLight;

    [Header("Trigger Renderers")]
    public Renderer leftTriggerRenderer;
    public Renderer rightTriggerRenderer;

    [Header("Shader Properties")]
    public string trafficLightStateProperty = "_TrafficState";
    public string triggerValueProperty = "_Value";

    [Header("Traffic Light Values")]
    public float redStateValue = 1f;
    public float yellowStateValue = 2f;
    public float greenStateValue = 3f;

    [Header("Trigger Values")]
    public float triggerRedValue = 0f;
    public float triggerYellowValue = 0.5f;
    public float triggerGreenValue = 1f;

    private int lightPropertyID;
    private int triggerPropertyID;

    private void Awake()
    {
        lightPropertyID =
            Shader.PropertyToID(trafficLightStateProperty);

        triggerPropertyID =
            Shader.PropertyToID(triggerValueProperty);

        SetWaiting();
    }

    // Ban đầu cả hai bên đều màu vàng
    public void SetWaiting()
    {
        SetRendererValue(
            leftTrafficLight,
            lightPropertyID,
            yellowStateValue
        );

        SetRendererValue(
            rightTrafficLight,
            lightPropertyID,
            yellowStateValue
        );

        SetRendererValue(
            leftTriggerRenderer,
            triggerPropertyID,
            triggerYellowValue
        );

        SetRendererValue(
            rightTriggerRenderer,
            triggerPropertyID,
            triggerYellowValue
        );
    }

    // Cập nhật màu theo đáp án đúng
    public void SetAnswered(int correctIndex)
    {
        if (correctIndex != 0 && correctIndex != 1)
            return;

        // Bên trái đúng
        bool leftCorrect = correctIndex == 0;

        // Cột đèn trái
        SetRendererValue(
            leftTrafficLight,
            lightPropertyID,
            leftCorrect ? greenStateValue : redStateValue
        );

        // Trigger trái
        SetRendererValue(
            leftTriggerRenderer,
            triggerPropertyID,
            leftCorrect ? triggerGreenValue : triggerRedValue
        );

        // Cột đèn phải
        SetRendererValue(
            rightTrafficLight,
            lightPropertyID,
            leftCorrect ? redStateValue : greenStateValue
        );

        // Trigger phải
        SetRendererValue(
            rightTriggerRenderer,
            triggerPropertyID,
            leftCorrect ? triggerRedValue : triggerGreenValue
        );

        Debug.Log("Da cap nhat trang thai Traffic!");
    }

    // Thay đổi Shader Property riêng từng Renderer
    private void SetRendererValue(
        Renderer targetRenderer,
        int propertyID,
        float value)
    {
        if (targetRenderer == null)
        {
            Debug.LogError("Chua gan Renderer!");
            return;
        }

        bool hasProperty = false;

        foreach (Material mat in targetRenderer.sharedMaterials)
        {
            if (mat != null && mat.HasProperty(propertyID))
            {
                hasProperty = true;
                break;
            }
        }

        if (!hasProperty)
        {
            Debug.LogError(
                targetRenderer.name +
                " khong co Shader Property: " + propertyID
            );
            return;
        }

        MaterialPropertyBlock block = new MaterialPropertyBlock();

        targetRenderer.GetPropertyBlock(block);

        block.SetFloat(propertyID, value);

        targetRenderer.SetPropertyBlock(block);

        Debug.Log(
            targetRenderer.name +
            " | Shader Value = " + value
        );
    }
}
