using System;
using System.Collections.Generic;
using System.Text;
using TextFormatterDecorator.application.component;

namespace TextFormatterDecorator.application.dekorators
{
    public class FontTextDekorator : BaseDecorator
    {
        string _font;
        public FontTextDekorator(IText textComponent , string font) : base(textComponent)
        {
            _font = font;
        }
        public override string TextFormat(string content)
        {
            return $"<font-{_font.ToUpper()}>" + _textComponent.TextFormat(content) + $"</font-{_font.ToUpper()}>";
        }
    }
}
