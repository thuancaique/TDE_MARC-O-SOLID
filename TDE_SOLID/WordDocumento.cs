using System;

namespace TDE_SOLID
{
    public class WordDocumento : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Gerando Word...");
        }
    }
}