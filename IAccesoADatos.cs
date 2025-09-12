using SpaceCadete;
using SpaceCadeteria;

public interface IAccesoADatos
{
    public Cadeteria CrearCadeteria(string rutaArchivoCadeteria);
    public List<Cadete> CargarCadete(string rutaArchivoCadete);
}