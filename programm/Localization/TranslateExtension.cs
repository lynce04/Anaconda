using System;
using System.Reflection;
using Microsoft.Maui.Controls;
using Conda_AI.Resources;

namespace Conda_AI.Markup
{
    [ContentProperty(nameof(Key))]
    public class TranslateExtension : IMarkupExtension<BindingBase>
    {
        public string Key { get; set; }

        public BindingBase ProvideValue(IServiceProvider serviceProvider)
        {
            return new Binding($"[{Key}]",  // Important fix: bind to the indexer! 
                               source: LocalizationResourceManager.Instance,
                               mode: BindingMode.OneWay);
        }

        object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider) =>
            ProvideValue(serviceProvider);
    }
}
