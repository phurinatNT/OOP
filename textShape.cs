using System;
using System.Collections.Generic;
using System.Text;

namespace WfaOOP104
{
    internal class textShape
    {
        //properties------------
        public double width { get; set; }
        public double height { get; set; }
        public string letter { get; set; }
        public string result { get; set; }
        //constructor-----------
        public textShape()
        {
            this.letter = "A";
            this.width = 0;
            this.height = 0;
        }
        public textShape(double width, double height)
        {
            this.letter = "A"; 
            this.width = width;
            this.height = height;
        }
        // methods--------------
        public void DrawTriangle()
        {   
           string result = "";
              for (int i = 1; i <= height; i++)
              {
                for (int j = 1; j <= i; j++)
                {
                     result += letter;
                }
                result += Environment.NewLine;
            }
              this.result = result;
        }
        public void DrawRectangle()
        {
            string result = "";
            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= width; j++)
                {
                    result += letter;
                }
                result += Environment.NewLine;
            }
            this.result = result;
        }
    }
}
