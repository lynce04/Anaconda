using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using Conda_AI.Resources;

namespace Conda_AI.Localization
{
    [ContentProperty(nameof(Key))]
    public class TranslateExtension : IMarkupExtension<BindingBase>
    {
        private static readonly ResourceManager resourceManager =
            new ResourceManager("Conda_AI.Resources.Resources", typeof(TranslateExtension).GetTypeInfo().Assembly);

        public string Key { get; set; }

        public BindingBase ProvideValue(IServiceProvider serviceProvider)
        {
            return new Binding(nameof(LocalizationResourceManager.Instance)[Key],
                               source: LocalizationResourceManager.Instance,
                               mode: BindingMode.OneWay);
        }

        object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider) =>
            ProvideValue(serviceProvider);
    }
}

