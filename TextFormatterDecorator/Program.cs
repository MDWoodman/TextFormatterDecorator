// See https://aka.ms/new-console-template for more information
using TextFormatterDecorator.application.component;


var textComponent = new Text();
Console.WriteLine("Plain Text: " + textComponent.TextFormat("Hello World"));
Console.WriteLine(
    "");
var boldTextDecorator = new TextFormatterDecorator.application.dekorators.BoldTextDecorator(textComponent);
Console.WriteLine("Bold Text: " + boldTextDecorator.TextFormat("Hello World"));
Console.WriteLine(
    "");
var colorTextDecorator = new TextFormatterDecorator.application.dekorators.ColorTextDecorator(boldTextDecorator, "red");
Console.WriteLine("Bold and Red Text: " + colorTextDecorator.TextFormat("Hello World"));
Console.WriteLine(
    "");
var fontTextDecorator = new TextFormatterDecorator.application.dekorators.FontTextDekorator(colorTextDecorator, "Arial");
Console.WriteLine("Bold, Red and Arial Font Text: " + fontTextDecorator.TextFormat("Hello World"));
Console.WriteLine(
    "");
Console.WriteLine("Press any key to exit...");
Console.ReadKey();

