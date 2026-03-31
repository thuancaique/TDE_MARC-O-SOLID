using System;

namespace TDE_SOLID
{
    public class TxtDocumento : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Gerando TXT...");
        }
    }
}