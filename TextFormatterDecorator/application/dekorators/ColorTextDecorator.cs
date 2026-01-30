using System;
using System.Collections.Generic;
using System.Text;
using TextFormatterDecorator.application.component;

namespace TextFormatterDecorator.application.dekorators
{
    public class ColorTextDecorator : BaseDecorator
    {
        string _color;
        public ColorTextDecorator(IText textComponent , string color) : base(textComponent)
        {
            _color = color;
        }
        public override string TextFormat(string content)
        {
            return $"<color-{_color.ToUpper()}>" + _textComponent.TextFormat(content) + $"</color-{_color.ToUpper()}>";
        }
    }
}
