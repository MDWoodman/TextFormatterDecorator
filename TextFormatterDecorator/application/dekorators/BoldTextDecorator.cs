using System;
using System.Collections.Generic;
using System.Text;
using TextFormatterDecorator.application.component;

namespace TextFormatterDecorator.application.dekorators
{
    public class BoldTextDecorator : BaseDecorator
    {

        public BoldTextDecorator(component.IText textComponent) : base(textComponent)
        {
        
        }
        public override string TextFormat(string content)
        {
            return "<b>" + _textComponent.TextFormat(content) + "</b>";
        }
    
    }
}
