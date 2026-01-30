using System;
using System.Collections.Generic;
using System.Text;

namespace TextFormatterDecorator.application.component
{
    public class Text : IText
    {
        public string TextFormat(string content)
        {
            return content;
        }
    }
}
