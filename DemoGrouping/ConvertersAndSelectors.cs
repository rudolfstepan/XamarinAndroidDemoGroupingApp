using System;

using DemoGrouping.Models;

using Xamarin.Forms;

namespace DemoGrouping.ViewModels
{
    public sealed class BoolToExpandTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            => (value is bool b && b) ? "Zuklappen" : "Aufklappen";

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            => false;
    }

    public sealed class TypeTemplateSelector : DataTemplateSelector
    {
        public DataTemplate GroupTemplate { get; set; }
        public DataTemplate LeafTemplate { get; set; }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
            => (item is GroupItem) ? GroupTemplate : LeafTemplate;
    }
}
