using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfFluentBuilder
{
    public class HtmlElement
    {
        public string Name { get; set; }
        public string Text { get; set; }

        public List<HtmlElement> Elements = new List<HtmlElement>();

        private const int indentSize = 2;

        public HtmlElement(string Name, string Text)
        { 
            this.Name = Name;
            this.Text = Text;
        }

        public HtmlElement() : this("", "") { }

        /// <summary>
        /// Get HTML element as a string
        /// </summary>
        /// <returns></returns>
        public override string ToString() => ToStringImpl(0);

        /// <summary>
        /// Everyone loves recursion
        /// </summary>
        /// <param name="indent"></param>
        /// <returns></returns>
        private string ToStringImpl(int indent)
        {
            var sb = new StringBuilder();   //A builder inside a builder
            var i = new string(' ', indentSize * indent);
            sb.Append($"{i}<{this.Name}>\n");

            if (!string.IsNullOrWhiteSpace(this.Text))
            {
                sb.Append(new string(' ', indentSize * (indent + 1)));
                sb.Append(this.Text);
                sb.Append('\n');
            }
            foreach (var e in Elements)
                sb.Append(e.ToStringImpl(indent + 1));

            sb.Append($"{i}</{this.Name}>\n");
            
            return sb.ToString();
        }










        #region factory method for fluent builder
        public static HtmlBuilder Create(string name) => new HtmlBuilder(name);
        #endregion
    }
}
