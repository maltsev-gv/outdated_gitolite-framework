using System;
using System.Globalization;
using System.Windows.Markup;
using Resto.Framework.WpfCommon.Converters;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public class MultiLambdaExtension : MarkupExtension
    {
        private readonly object[] Arguments = new object[4];
        private string Expression { get; set; }
        
        public MultiLambdaExtension() { }
        
        public MultiLambdaExtension(string expression)
        {
            Expression = expression;
        }
        
        public MultiLambdaExtension(string expression, object x0)
        {
            Expression = expression;
            Arguments[0] = x0;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return new MultiLambdaConverter().Convert(Arguments, typeof (object), Expression, CultureInfo.CurrentUICulture);
        }
    }
}