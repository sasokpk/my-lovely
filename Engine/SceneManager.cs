using ForeverNow.Models;

namespace ForeverNow.Engine;

public class SceneManager
{
    public Chapter CurrentChapter { get; private set; } = Chapter.Amnesia;
    public bool IsTransitioning { get; private set; }
    public event Action? OnSceneChange;

    public async Task NavigateToAsync(Chapter chapter)
    {

        if (IsTransitioning)
        {
            return;
        }
        IsTransitioning = true;
        OnSceneChange?.Invoke();
        await Task.Delay(800);
        CurrentChapter = chapter;
        OnSceneChange?.Invoke();
        await Task.Delay(100);
        IsTransitioning = false;
        OnSceneChange?.Invoke();
    }

    public async Task NextAsync()
    {
        if (CurrentChapter == Chapter.ForeverNow)
            return;

        await NavigateToAsync(CurrentChapter + 1);
    }
    public async Task PreviousAsync()
    {
        if (CurrentChapter == Chapter.ForeverNow)
            return;

        await NavigateToAsync(CurrentChapter - 1);
    }
}