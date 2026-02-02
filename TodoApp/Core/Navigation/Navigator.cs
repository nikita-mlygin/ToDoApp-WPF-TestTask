using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Core.Abstractions;

namespace TodoApp.Core.Navigation;

public sealed partial class Navigator(Func<Type, BasePageViewModel> factory) : ObservableObject
{
    public List<BasePageViewModel> History { get; } = [];

    // индекс текущей страницы в истории
    private int currentIndex = -1;

    [ObservableProperty]
    private BasePageViewModel currentPageVm = null!;

    [RelayCommand]
    private void Open(BasePageViewModel page)
    {
        // если мы не в конце, значит есть “будущее” → обрезаем
        if (currentIndex < History.Count - 1)
            History.RemoveRange(currentIndex + 1, History.Count - currentIndex - 1);

        History.Add(page);
        currentIndex = History.Count - 1;
        CurrentPageVm = page;
    }

    public void Open<T>()
        where T : BasePageViewModel
    {
        OpenByTypeCommand.Execute(typeof(T));
    }

    [RelayCommand]
    private void OpenByType(Type pageVmType)
    {
        var page = factory(pageVmType);

        if (currentIndex < History.Count - 1)
            History.RemoveRange(currentIndex + 1, History.Count - currentIndex - 1);

        History.Add(page);
        currentIndex = History.Count - 1;
        CurrentPageVm = page;
    }

    [RelayCommand]
    private void Back(int shift = 1)
    {
        if (CanBack(shift))
        {
            currentIndex -= shift;
            CurrentPageVm = History[currentIndex];
        }
    }

    [RelayCommand]
    private void Forward(int shift = 1)
    {
        if (CanForward(shift))
        {
            currentIndex += shift;
            CurrentPageVm = History[currentIndex];
        }
    }

    public bool CanBack(int shift = 1) => currentIndex - shift >= 0;

    public bool CanForward(int shift = 1) => currentIndex + shift < History.Count;
}
