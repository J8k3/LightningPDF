using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;

namespace pdfman
{
    public class OrderingUtil
    {
        public static int[] StandardFrontToBackReorder(PdfReader inputReader)
        {
            List<int> order = new List<int>();

            bool unevenPageCount = IsOdd(inputReader.NumberOfPages);
            int leftMidPoint = Convert.ToInt32(Math.Floor(inputReader.NumberOfPages / 2d));
            int rightMidPoint = leftMidPoint + 1;
            int backCounter = inputReader.NumberOfPages;

            for (int frontCounter = 1; frontCounter <= leftMidPoint; frontCounter++)
            {
                // Take From Front
                order.Add(frontCounter);

                // Take From Middle
                order.Add(backCounter);
                backCounter--;

                if (unevenPageCount && (rightMidPoint == backCounter))
                {
                    // Add The Last Page
                    order.Add(backCounter);
                }
            }

            return order.ToArray();
        }

        public static bool IsOdd(double value)
        {
            return value % 2 != 0;
        }
    }
}