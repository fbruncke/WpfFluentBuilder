using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WpfFluentBuilder
{
        public class HtmlBuilder
        {

            protected readonly string rootName;
            protected HtmlElement root = new HtmlElement();

            public HtmlBuilder(string rootName)
            {
                this.rootName = rootName;
                root.Name = rootName;
            }

            public void AddChild(string childName, string childText)
            {
                var e = new HtmlElement(childName, childText);
                root.Elements.Add(e);
            }

            public override string ToString() => root.ToString();

            #region fluent builder
            public HtmlBuilder AddFluentChild(string childName, string childText)
            {
                var e = new HtmlElement(childName, childText);
                root.Elements.Add(e);
                return this;
            }
            #endregion

            #region implicit operator
            public static implicit operator HtmlElement(HtmlBuilder builder)
            {
                return builder.root;
            }

            /// <summary>
            /// This is how Microsoft often shows their intent
            /// when using the fluent builder pattern
            /// </summary>
            /// <returns></returns>
            public HtmlElement Build() => root;
            #endregion
        }
}