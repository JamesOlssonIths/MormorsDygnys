using System;
using Client.Enums;
using Client.Interfaces;
using Client.ViewModels;

namespace Client.Factories;

public class PageVeiwFactory : IPageViewFactory
{
    private readonly Func<PageViewEnum, ViewModelBase> _pageFactory;

    public PageVeiwFactory(Func<PageViewEnum, ViewModelBase> pageFactory)
    {
        _pageFactory = pageFactory;
    }

    public ViewModelBase LoadPageViewModel(PageViewEnum page)
    {
        return _pageFactory.Invoke(page);
    }
}