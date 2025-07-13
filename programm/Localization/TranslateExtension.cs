using System;
using System.Reflection;
using Microsoft.Maui.Controls;
using Conda_AI.Resources;

namespace Conda_AI.Localization
{
    [ContentProperty(nameof(Key))]
    public class TranslateExtension : IMarkupExtension<BindingBase> //to make sure that the localizatinResourceManager exists
    {
        public string Key { get; set; }

        public BindingBase ProvideValue(IServiceProvider serviceProvider)
        {
            return new Binding($"[{Key}]",  // Important fix: bind to the indexer! 
                               source: LocalizationResourceManager.Instance,     //because of the "key" present in LocalizationResourceManager
                               mode: BindingMode.OneWay);
        }

        object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider) =>
            ProvideValue(serviceProvider);
    }
}
