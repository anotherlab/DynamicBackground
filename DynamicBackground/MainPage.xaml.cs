using SkiaSharp;

namespace DynamicBackground;

public partial class MainPage : ContentPage
{
    int count = 0;
    private Random _random = new Random();

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }

    /// <summary>
    /// Will get called if the page is resized (e.g. orientation change) or when it first appears and has a size.
    /// </summary>
    /// <param name="width"></param>
    /// <param name="height"></param>
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        // This does the magic
        this.BackgroundImageSource = GenerateBackgroundImage();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="canvas"></param>
    /// <param name="info"></param>
    private void DrawAbstractShapes(SKCanvas canvas, SKImageInfo info)
    {
        // Determine how many layers of blur to add
        int numShapes = _random.Next(3, 7); // More shapes = more complexity

        for (int i = 0; i < numShapes; i++)
        {
            // -- 1. Create a random Color for the shape --
            // We focus on bright blues, greens, or cyans to stand out from dark background.
            // We keep alpha (transparency) low so shapes overlay softly.
            byte red = (byte)_random.Next(0, 50); // Keep red low for a blue vibe
            byte green = (byte)_random.Next(100, 255);
            byte blue = (byte)_random.Next(150, 255);
            byte alpha = (byte)_random.Next(30, 80); // 30-80 out of 255 is quite translucent

            SKColor shapeColor = new SKColor(red, green, blue, alpha);

            // -- 2. Create the blur effect --
            // The blur sigma controls how hazy the edge is. High values give that "misty" look.
            // We scale it based on the screen size so it looks right on all devices.
            float baseBlurSigma = Math.Max(info.Width, info.Height) / 10f; // Scale factor
            float blurSigma = (float)_random.NextDouble() * baseBlurSigma + (baseBlurSigma * 0.5f);

            // Use an Outer blur to fade the edge of the shape completely
            using (SKPaint blurPaint = new SKPaint())
            {
                blurPaint.IsAntialias = true;
                blurPaint.Color = shapeColor;
                blurPaint.Style = SKPaintStyle.Fill;

                // This is the magic line that creates the softness
                blurPaint.MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, blurSigma);

                // -- 3. Define the Shape Geometry --
                // We draw large, soft, overlapping circles/ovals.
                float maxWidth = info.Width * 1.5f; // Can go off screen
                float maxHeight = info.Height * 1.5f;

                float radiusX = (float)_random.NextDouble() * (maxWidth * 0.6f) + (maxWidth * 0.2f);
                float radiusY = (float)_random.NextDouble() * (maxHeight * 0.6f) + (maxHeight * 0.2f);

                // Random position, often near the center or edges to overlay
                float centerX = (float)_random.NextDouble() * info.Width;
                float centerY = (float)_random.NextDouble() * info.Height;

                SKRect ovalRect = new SKRect(
                    centerX - radiusX,
                    centerY - radiusY,
                    centerX + radiusX,
                    centerY + radiusY
                );

                // -- 4. Draw the blurred shape onto the canvas --
                canvas.DrawOval(ovalRect, blurPaint);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private ImageSource GenerateBackgroundImage()
    {
        // 1. Get dimensions (defaulting to 1080x2400 if the page isn't layouted yet)
        int width = (int)(this.Width > 0 ? this.Width : 1080);
        int height = (int)(this.Height > 0 ? this.Height : 2400);

        // 2. Create the info struct (No 'using' here!)
        SKImageInfo info = new SKImageInfo(width, height);

        // 3. Create an off-screen surface (This DOES need 'using')
        using (SKSurface surface = SKSurface.Create(info))
        {
            SKCanvas canvas = surface.Canvas;

            // --- DRAWING LOGIC ---
            canvas.Clear(SKColors.Black);
            DrawAbstractShapes(canvas, info); // Use the logic from our previous step
                                              // ---------------------

            // 4. Snapshot the surface into an image and encode to PNG
            using (SKImage image = surface.Snapshot())
            using (SKData data = image.Encode(SKEncodedImageFormat.Png, 100))
            {
                // 5. Convert to a stream for MAUI
                var ms = new MemoryStream();
                data.SaveTo(ms);
                ms.Seek(0, SeekOrigin.Begin);

                return ImageSource.FromStream(() => ms);
            }
        }
    }

}
