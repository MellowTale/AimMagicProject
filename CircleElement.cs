using UnityEngine;
using UnityEngine.UIElements;

public sealed class WheelElement : VisualElement
{
    public float OuterRadius = 200f;
    public float InnerRadius = 80f;
    public float StartDeg = -30f;
    public float EndDeg = 30f;
    public Color FillColor = new Color(0.2f, 0.7f, 1f, 1f);

    public WheelElement()
    {
        generateVisualContent += OnGenerateVisualContent;
    }

    private void OnGenerateVisualContent(MeshGenerationContext context)
    {
        var painter = context.painter2D;
        painter.fillColor = FillColor;

        var center = new Vector2(contentRect.width * 0.5f, contentRect.height * 0.5f);

        // 念のため半径が描画領域を超えすぎないようにする
        //float maxR = Mathf.Min(contentRect.width, contentRect.height) * 0.5f - 2f;
        //float outer = Mathf.Min(OuterRadius, maxR);
        //float inner = Mathf.Min(InnerRadius, outer - 1f);

        var outerStart = center + DegToDir(StartDeg) * OuterRadius;
        var innerEnd = center + DegToDir(EndDeg) * InnerRadius;

        painter.BeginPath();

        // 外側の弧
        painter.MoveTo(outerStart);
        painter.Arc(
            center,
            OuterRadius,
            Angle.Degrees(StartDeg),
            Angle.Degrees(EndDeg),
            ArcDirection.Clockwise
        );

        // 外側→内側へつなぐ
        painter.LineTo(innerEnd);

        // 内側の弧は逆向き
        painter.Arc(
            center,
            InnerRadius,
            Angle.Degrees(EndDeg),
            Angle.Degrees(StartDeg),
            ArcDirection.CounterClockwise
        );

        painter.ClosePath();
        painter.Fill();
    }

    private static Vector2 DegToDir(float deg)
    {
        float rad = deg * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }
}