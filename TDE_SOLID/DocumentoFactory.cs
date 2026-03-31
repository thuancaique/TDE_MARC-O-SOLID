namespace TDE_SOLID
{
    public class DocumentoFactory
    {
        public static IDocumento Criar(string tipo)
        {
            if (tipo == "PDF")
                return new PdfDocumento();

            if (tipo == "WORD")
                return new WordDocumento();

            if (tipo == "TXT")
                return new TxtDocumento();

            throw new Exception("Tipo de documento inválido");
        }
    }
}
