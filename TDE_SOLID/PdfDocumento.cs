using System;

namespace TDE_SOLID
{
    public class PdfDocumento : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Gerando PDF...");
        }
    }
}