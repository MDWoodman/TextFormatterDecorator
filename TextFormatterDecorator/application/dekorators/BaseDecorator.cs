using System;
using System.Collections.Generic;
using System.Text;
using TextFormatterDecorator.application.component;

namespace TextFormatterDecorator.application.dekorators
{
    public abstract class BaseDecorator : IText
    {
        protected IText _textComponent;
        public BaseDecorator(IText textComponent)
        {
            _textComponent = textComponent;
        }
        public virtual string TextFormat(string content)
        {
            return _textComponent.TextFormat(content);
        }
    }
}
