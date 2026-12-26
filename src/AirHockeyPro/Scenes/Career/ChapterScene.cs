using Microsoft.Xna.Framework;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Rendering;

namespace AirHockeyPro.Scenes.Career;

/// <summary>
/// A page of the story, shown the first time a stage is opened: chapter number, title and a
/// short text. The text appears letter by letter, like a typewriter; any key shows it all,
/// and a second press continues.
/// </summary>
public sealed class ChapterScene : Scene
{
    private const float LettersPerSecond = 55f;
    private readonly CareerStage _stage;
    private readonly IScene _next;
    private float _elapsed;

    /// <summary>Creates the chapter page.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="stage">Stage whose chapter is told.</param>
    /// <param name="next">Scene shown afterwards (the bracket).</param>
    public ChapterScene(GameServices services, CareerStage stage, IScene next)
        : base(services)
    {
        _stage = stage;
        _next = next;
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _elapsed += deltaSeconds;

        if (Input.Confirm || Input.LeftClicked || Input.Back)
        {
            var fullText = Text.Get($"chapter.{_stage}.text");
            if (VisibleLetters() < fullText.Length)
            {
                // First press: finish the typewriter at once.
                _elapsed = fullText.Length / LettersPerSecond;
            }
            else
            {
                Services.Scenes.Switch(_next);
            }
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.Dim(renderer, 0.35f);
        var theme = renderer.Theme;

        renderer.DrawText(renderer.UiFont, Text.Format("chapter.number", CareerText.ChapterNumber(_stage)), new Vector2(640f, 120f), theme.Accent, TextAlign.Center);
        renderer.DrawText(renderer.TitleFont, Text.Get($"chapter.{_stage}.title"), new Vector2(640f, 165f), theme.Text, TextAlign.Center, 0.8f);

        // Wrap the whole text first, then reveal it line by line: this way a word never jumps
        // to the next line halfway through being typed.
        const float scale = 0.85f;
        var budget = VisibleLetters();
        var y = 280f;
        foreach (var line in Renderer.WrapLines(renderer.UiFont, Text.Get($"chapter.{_stage}.text"), 900f, scale))
        {
            if (budget <= 0)
            {
                break;
            }

            var visible = line[..System.Math.Min(line.Length, budget)];
            renderer.DrawText(renderer.UiFont, visible, new Vector2(640f - renderer.MeasureWidth(renderer.UiFont, line, scale) / 2f, y), theme.Text, TextAlign.Left, scale);
            budget -= line.Length + 1;
            y += renderer.UiFont.LineSpacing * scale;
        }

        if (VisibleLetters() >= Text.Get($"chapter.{_stage}.text").Length)
        {
            ScreenDrawing.DrawFooter(renderer, Services.Hint("chapter.continue"), 620f);
        }
    }

    /// <summary>How many letters the typewriter has revealed so far.</summary>
    private int VisibleLetters() => (int)(_elapsed * LettersPerSecond);
}
