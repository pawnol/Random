using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Calculator_Pawelski
{
    public class Expression
    {
        public string StringExpression { get; private set; }
        public double Result { get; private set; }
        public List<string> Steps { get; private set; }

        private static string[] _mdSymbols = { "x", "÷" };
        private static string[] _asSymbols = { "+", "-" };

        private delegate double Operation(double d1, double d2);
        private static Operation[] operations = { (d1, d2) => d1 * d2,
                                                  (d1, d2) => d1 / d2,
                                                  (d1, d2) => d1 + d2,
                                                  (d1, d2) => d1 - d2 };

        public Expression(string expression)
        {
            StringExpression = expression;
            Steps = new List<string>();
            Evaluate();
        }

        private void Evaluate()
        {
            List<string> chunkedExpression = ChunkExpression();
            RecordStep(chunkedExpression);
            while (SymbolExists(chunkedExpression, _mdSymbols, out int index))
            {
                chunkedExpression = ComputeStep(chunkedExpression, index);
                RecordStep(chunkedExpression);
            }
            while (SymbolExists(chunkedExpression, _asSymbols, out int index))
            {
                chunkedExpression = ComputeStep(chunkedExpression, index);
                RecordStep(chunkedExpression);
            }
            double.TryParse(chunkedExpression[0], out double _tmp);
            Result = _tmp;
        }

        private List<string> ChunkExpression()
        {
            List<string> chunks = new List<string>();
            string chunk = "";
            foreach (char c in StringExpression)
            {
                if (!_mdSymbols.Contains(c.ToString()) && !_asSymbols.Contains(c.ToString()))
                {
                    chunk += c;
                }
                else if (c == '-' && chunk.Length == 0)
                {
                    chunk += c;
                }
                else
                {
                    chunks.Add(chunk);
                    chunks.Add(c.ToString());
                    chunk = "";
                }
            }
            chunks.Add(chunk);
            return chunks;
        }

        private bool SymbolExists(List<string> chunkedExpression, string[] symbols, out int index)
        {
            int i = 0;
            foreach (string chunk in chunkedExpression)
            {
                if (_mdSymbols.Contains(chunk) || _asSymbols.Contains(chunk))
                {
                    index = i;
                    return true;
                }
                i++;
            }
            index = -1;
            return false;
        }

        private void RecordStep(List<string> chunkedExpression)
        {
            string expression = "";
            foreach(string chunk in chunkedExpression)
            {
                expression += chunk;
            }
            Steps.Add(expression);
        }

        private List<string> ComputeStep(List<string> chunkedExpression, int symbolLocation)
        {
            double result = 0;
            int previousOperationsCount = 0;
            if (double.TryParse(chunkedExpression[symbolLocation - 1], out double d1) 
                && double.TryParse(chunkedExpression[symbolLocation + 1], out double d2))
            {
                int i = Array.IndexOf(_mdSymbols, chunkedExpression[symbolLocation]);
                if ( i >= 0)
                {
                    result = operations[i](d1, d2);
                }
                i = Array.IndexOf(_asSymbols, chunkedExpression[symbolLocation]);
                previousOperationsCount += _mdSymbols.Length;
                if (i >= 0)
                {
                    result = operations[i + previousOperationsCount](d1, d2);
                }

                chunkedExpression[symbolLocation] = result.ToString();
                chunkedExpression.RemoveAt(symbolLocation - 1);
                chunkedExpression.RemoveAt(symbolLocation);
            }
            else
            {
                throw new Exception("ERROR");
            }
            return chunkedExpression;
        }
    }
}