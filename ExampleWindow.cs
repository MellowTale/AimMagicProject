//using System.Drawing;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class ExampleWindow : EditorWindow
{
    public void CreateGUI()
    {
        float outerRadius = 200f;
        float innerRadius = 80f;

        // 6分割
        int count = 6;

        // 1区画60度のうち、50度描いて10度空ける例
        float stepAngle = 60f;

        var container = new VisualElement();
        container.style.width = 500;
        container.style.height = 500;
        container.style.position = Position.Relative;

        rootVisualElement.Add(container);

        for (int i = 0; i < count; i++)
        {
            float centerAngle = i * stepAngle;

            var element = new WheelElement
            {
                OuterRadius = outerRadius,
                InnerRadius = innerRadius,
                StartDeg = centerAngle - stepAngle * 0.5f,
                EndDeg = centerAngle + stepAngle * 0.5f,
                //FillColor = Color.HSVToRGB(i / (float)count, 0.7f, 0.9f)
                FillColor = new Color(0.8f, 0.8f, 0.8f, 0.5f)
            };

            // 少し外に押し出す距離
            float pushDistance = 10f;

            Vector2 offset = DegToDir(centerAngle) * pushDistance;

            float size = 500;
            element.style.position = Position.Absolute;
            element.style.left = offset.x;
            element.style.top = offset.y;
            element.style.width = size;
            element.style.height = size;

            container.Add(element);
        }
    }

    [MenuItem("Window/Example")]
    private static void Open()
    {
        GetWindow<ExampleWindow>();
    }

    private static Vector2 DegToDir(float deg)
    {
        float rad = deg * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }
}