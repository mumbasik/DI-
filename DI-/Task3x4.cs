using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using static DI_.Program;


namespace DI_
{
    internal class Task3x4
    {
       
            public interface IFigure
            {
                string Name();
                string Shape();
            }

            public class Triangle : IFigure
            {
                public string Name() => "Triangle";
                public string Shape() => "3 sides";
            }

            public class Square : IFigure
            {
                public string Name() => "Square";
                public string Shape() => "4 sides";
            }

            public class Rectangle : IFigure
            {
                public string Name() => "Rectangle";
                public string Shape() => "4 sides, opposite sides equal";
            }

            public class Figure
            {
                IFigure figure;
                IPrint output;

                public Figure(IFigure figure, IPrint output)
                {
                    this.figure = figure;
                    this.output = output;
                }

                public void Print()
                {
                    output.Message($"Figure: {figure.Name()} - {figure.Shape()}");
                }
            }
            }
}
