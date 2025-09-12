using SpaceCadete;
using SpaceCadeteria;
using SpacePedidos;

namespace SpaceHelperArchivos;

public class AccesoADatosCSV : IAccesoADatos //Heredo la interfaz
{
    public List<Cadete> CargarCadete(string rutaArchivoCadete)
    {
        var cadetes = new List<Cadete>();
        if (File.Exists(rutaArchivoCadete))
        {
            using (var infoDeCadetes = new StreamReader(rutaArchivoCadete))
            {
                while (!infoDeCadetes.EndOfStream)
                {
                    string linea = infoDeCadetes.ReadLine();
                    string[] datosCadete = linea.Split(';');

                    int id = int.Parse(datosCadete[0]);
                    string nombre = datosCadete[1];
                    string direccion = datosCadete[2];
                    string telefono = datosCadete[3];

                    cadetes.Add(new Cadete(id, nombre, direccion, telefono));
                }
            }
        }
        return cadetes;
    }

    public Cadeteria CrearCadeteria(string rutaArchivoCadeteria)
    {
        Cadeteria cadeteria = null;
        if (File.Exists(rutaArchivoCadeteria))
        {
            string[] linea = File.ReadAllLines(rutaArchivoCadeteria);
            string primeraLinea = linea[0];
            string[] datosCadeteria = primeraLinea.Split(',');
            string nombre = datosCadeteria[0];
            string telefono = datosCadeteria[1];

            cadeteria = new Cadeteria(nombre, telefono);
        }
        return cadeteria;
    }
}