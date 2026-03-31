using TDE_SOLID;

IDocumento doc1 = DocumentoFactory.Criar("PDF");
doc1.Gerar();

IDocumento doc2 = DocumentoFactory.Criar("WORD");
doc2.Gerar();

IDocumento doc3 = DocumentoFactory.Criar("TXT");
doc3.Gerar();