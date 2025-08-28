using Rive.Components;
using Rive;
using UnityEngine;

/// <summary>
/// A procedural drawing that draws a blue rectangle with three red triangles
/// orbiting inside it, driven by currentTime. The three orbiting triangles
/// lerp through rainbow colors based on their orbit angle.
/// </summary>
public class TestProceduralDrawing : ProceduralDrawing
    {
    private Path m_rectanglePath;
    private Path m_trianglePath;
    private Paint m_rectanglePaint;
    private Paint m_trianglePaint;
    private Path m_clipPath;

    public float currentTime;

    // triangle size percent of usable vertical space
    private const float TRIANGLE_SIZE_PERCENT = 0.25f;
    private const float EQUAL_SIDED_TRIANGLE_RATIO = 0.866f;

    // if true, call Translate(ty, tx) because your renderer's Y param moves X
    public bool swapTranslate = true;

    // how fast the triangles rotate (radians/second)
    public float rotationSpeed = 1.0f;

    public override void Draw(IRenderer renderer, AABB frame, RenderContext renderContext)
        {
        float width = frame.maxX - frame.minX;
        float height = frame.maxY - frame.minY;
        float padding = Mathf.Min(width, height) * 0.1f; // 10% padding

        if (renderContext.ClippingMode == RenderContext.ClippingModeSetting.CheckClipping)
            {
            SetupClipping(renderer, frame);
            }

        if (m_rectanglePath == null) InitializePaths(frame.minX, frame.minY, width, height, padding);

        // Draw the blue rectangle
        renderer.Draw(m_rectanglePath, m_rectanglePaint);

        // center of rectangle (we used this center when creating the triangle path)
        float centerX = frame.minX + width * 0.5f;
        float centerY = frame.minY + height * 0.5f;

        // cheap orbit radius estimate (keeps triangles inside padding). We avoid expensive sqrt by using min(halfW, halfH).
        float halfW = Mathf.Max(0f, width * 0.5f - padding);
        float halfH = Mathf.Max(0f, height * 0.5f - padding);
        float maxInner = Mathf.Min(halfW, halfH);

        // centroid->vertex distance for equilateral triangle (2/3 * height)
        float usableHeight = Mathf.Max(1f, height - padding * 2f);
        float triangleHeight = Mathf.Max(1f, usableHeight * TRIANGLE_SIZE_PERCENT);
        float centroidToVertex = (2f / 3f) * triangleHeight;

        // orbit radius so triangle tips can reach corners (approx)
        float orbitRadius = Mathf.Max(0f, maxInner - centroidToVertex);

        // Draw the center triangle in static red (original)
        m_trianglePaint.Color = new Rive.Color(0xFFFF0000); // solid red for center
        renderer.Draw(m_trianglePath, m_trianglePaint);

        // Base angle from time
        float baseAngle = currentTime * rotationSpeed;

        // Save once before the loop (you asked to save before loop)
        renderer.Save();

        // Draw 3 triangles 120 degrees apart using save/restore pattern
        for (int i = 0; i < 3; i++)
            {
            // compute angle and orbit position (cheap)
            float angle = baseAngle + i * (2f * Mathf.PI / 3f);
            float c = Mathf.Cos(angle);
            float s = Mathf.Sin(angle);

            float triCenterX = centerX + orbitRadius * c;
            float triCenterY = centerY + orbitRadius * s;

            // compute translation needed relative to the triangle's original absolute center
            float translateX = triCenterX - centerX;
            float translateY = triCenterY - centerY;

            // set paint color based on angle -> hue (0..1). Use HSV->RGB then convert to ARGB uint.
            float hue = Mathf.Repeat(angle / (2f * Mathf.PI), 1f); // normalized 0..1
            UnityEngine.Color rgb = UnityEngine.Color.HSVToRGB(hue, 1f, 1f);    // bright rainbow color
            uint argb = ColorToRiveARGB(rgb, 255);                 // full alpha

            m_trianglePaint.Color = new Rive.Color(argb);

            // Apply translate (respecting the axis quirk via swapTranslate).
            if (swapTranslate)
                {
                renderer.Translate(translateY, translateX);
                }
            else
                {
                renderer.Translate(translateX, translateY);
                }

            // draw the translated triangle with the per-triangle paint
            renderer.Draw(m_trianglePath, m_trianglePaint);

            // restore to the saved state (end of this loop iteration)
            renderer.Restore();

            // re-save so next iteration starts from the same saved base transform
            renderer.Save();
            }

        // Final restore to pop the initial Save we did before the loop
        renderer.Restore();
        }

    private void InitializePaths(float minX, float minY, float width, float height, float padding)
        {
        // Rectangle
        m_rectanglePath = new Path();
        m_rectanglePaint = new Paint
            {
            Color = new Rive.Color(0xFF0000FF), // Blue
            Style = PaintingStyle.Fill,
            Join = StrokeJoin.Round,
            Thickness = 2.0f
            };

        m_rectanglePath.MoveTo(minX + padding, minY + padding);
        m_rectanglePath.LineTo(minX + width - padding, minY + padding);
        m_rectanglePath.LineTo(minX + width - padding, minY + height - padding);
        m_rectanglePath.LineTo(minX + padding, minY + height - padding);
        m_rectanglePath.Close();

        // Triangle path (absolute coordinates centered at the rectangle center)
        m_trianglePath = new Path();
        m_trianglePaint = new Paint
            {
            Color = new Rive.Color(0xFFFF0000), // default Red
            Style = PaintingStyle.Fill,
            Join = StrokeJoin.Round,
            Thickness = 2.0f
            };

        // Keep triangle size reasonable: available height after padding = height - padding*2
        float heightAfterPadding = Mathf.Max(1f, height - padding * 2f);
        float triangleHeight = Mathf.Max(1f, heightAfterPadding * TRIANGLE_SIZE_PERCENT);
        float triangleWidth = triangleHeight * EQUAL_SIDED_TRIANGLE_RATIO;

        // center coordinates used for absolute triangle path
        float centerX = minX + width * 0.5f;
        float centerY = minY + height * 0.5f;

        // Draw triangle centered at centerX/centerY (same approach as your original)
        m_trianglePath.MoveTo(centerX, centerY - triangleHeight / 2f);
        m_trianglePath.LineTo(centerX + triangleWidth / 2f, centerY + triangleHeight / 2f);
        m_trianglePath.LineTo(centerX - triangleWidth / 2f, centerY + triangleHeight / 2f);
        m_trianglePath.Close();
        }

    private void SetupClipping(IRenderer renderer, AABB frame)
        {
        if (m_clipPath == null)
            {
            m_clipPath = new Path();
            }
        else
            {
            m_clipPath.Reset();
            }

        m_clipPath.MoveTo(frame.minX, frame.minY);
        m_clipPath.LineTo(frame.maxX, frame.minY);
        m_clipPath.LineTo(frame.maxX, frame.maxY);
        m_clipPath.LineTo(frame.minX, frame.maxY);
        m_clipPath.Close();
        renderer.Clip(m_clipPath);
        }

    // Convert UnityEngine.Color (RGB floats 0..1) + alpha byte to ARGB uint expected by Rive.Color
    private static uint ColorToRiveARGB(UnityEngine.Color c, byte a)
        {
        int r = Mathf.Clamp((int)(c.r * 255f), 0, 255);
        int g = Mathf.Clamp((int)(c.g * 255f), 0, 255);
        int b = Mathf.Clamp((int)(c.b * 255f), 0, 255);
        uint argb = (uint)((a << 24) | (r << 16) | (g << 8) | b);
        return argb;
        }

    // Advance updates time and requests redraw
    public override bool Advance(float deltaTime)
        {
        currentTime += deltaTime;
        return true; // request redraw while animating
        }
    }