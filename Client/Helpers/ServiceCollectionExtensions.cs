using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Infrastructure.Data;
using Infrastructure.Data.Repo;
using Infrasturcture.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection Collection)
    {
        Collection.AddDbContext<MormorsDagnysDbContext>();
        Collection.AddSingleton<MainViewModel>();
        Collection.AddTransient<SupplierViewModel>();
        Collection.AddTransient<IngredientsViewModel>();
        Collection.AddSingleton<PageVeiwFactory>();
        Collection.AddScoped<ISupplierRepo, SupplierRepo>();


        Collection.AddSingleton<Func<PageViewEnum, ViewModelBase>>(c=> name => name switch
        {
            PageViewEnum.Supplier => c.GetRequiredService<SupplierViewModel>(),
            PageViewEnum.Ingredients => c.GetRequiredService<IngredientsViewModel>(),
            _ => throw new InvalidOperationException()

        });
    }


}