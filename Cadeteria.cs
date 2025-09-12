namespace SpaceCadeteria2;

using System.Data.Common;
using System.Linq.Expressions;
using SpaceCadete;
using SpaceCliente;
using SpacePedidos;
public class Cadeteria2
{
    const int PRECIO_ENTREGA = 500;

    private string nombre;
    private string telefono;
    private List<Cadete> listadoCadetes;
    private List<Pedido> listadoPedidos;

    public string Nombre { get => nombre; }
    public string Telefono { get => telefono; }
    public List<Cadete> ListadoCadetes { get => listadoCadetes; set => listadoCadetes = value; }
    public List<Pedido> ListadoPedidos { get => listadoPedidos; set => listadoPedidos = value; }

    public Cadeteria2(string nombre, string telefono)
    {
        this.nombre = nombre;
        this.telefono = telefono;
        ListadoCadetes = new List<Cadete>();
        ListadoPedidos = new List<Pedido>();
    }

    public Cadete BuscarCadetePorId(int idCadete)
    {
        return ListadoCadetes.Find(cadete => cadete.Id == idCadete);
    }

    public Pedido BuscarPedido(int nroPedido)
    {
        return ListadoPedidos.Find(pedido => pedido.NumeroPedido == nroPedido);
    }

    public bool DarAltaCadete(int idCadete, string nombre, string telefono, string direccion) //Para crear un nuevo cadete
    {
        var existeCadete = BuscarCadetePorId(idCadete);
        if (existeCadete is not null) return false;
        var nuevoCadete = new Cadete(idCadete, nombre, direccion, telefono);

        listadoCadetes.Add(nuevoCadete);
        return true;

    }
    public bool DarAltaPedido(string nombre, string direccion, string telefono, string datosReferencia, int nroPedido, string observacion)
    {
        var existePedido = BuscarPedido(nroPedido);
        if (existePedido is not null) return false; // Veo si ya existe un pedido con ese numero

        var nuevoPedido = new Pedido(nroPedido, observacion, nombre, direccion, telefono, datosReferencia, EstadoPedido.Pendiente);

        listadoPedidos.Add(nuevoPedido);
        return true;

    }

    public bool AsignarCadetePedido(int nroPedido, int idCadete)
    {
        var pedido = BuscarPedido(nroPedido);
        var cadete = BuscarCadetePorId(idCadete);
        if (pedido is null || cadete is null) return false;
        if (pedido.EstadoActualDelPedido == EstadoPedido.Pendiente)
        {
            pedido.Cadete = cadete;
            CambiarEstado(pedido.NumeroPedido, EstadoPedido.Asignado);
            return true;
        }
        if (pedido.EstadoActualDelPedido == EstadoPedido.Asignado)
        {
            ReasignarPedido(pedido.NumeroPedido, cadete.Id);
            return true;
        }
        if (pedido.EstadoActualDelPedido == EstadoPedido.Cancelado || EstadoPedido.Entregado == pedido.EstadoActualDelPedido) return false;
        return false;
    }

    public bool ReasignarPedido(int nroPedido, int idCadeteNuevo)
    {
        var pedidoAReasignar = BuscarPedido(nroPedido); //Busco el pedido a reasignar
        bool pedidoReasignado = false;
        var nuevoCadete = BuscarCadetePorId(idCadeteNuevo); //Busco el nuevo cadete
        if (pedidoAReasignar is not null && nuevoCadete is not null && pedidoAReasignar.EstadoActualDelPedido == EstadoPedido.Asignado) //Si ninguno de los dos es falso
        {
            pedidoAReasignar.Cadete = nuevoCadete; //Asigno nuevo cadete
            pedidoReasignado = true; //Cambio la bandera
        }
        return pedidoReasignado; //Devuelvo segun corresponda
    }
    public bool CambiarEstado(int numeroPedido, EstadoPedido nuevoEstado)
    {
        var pedido = BuscarPedido(numeroPedido);
        if (pedido is not null)
        {
            if (pedido.EstadoActualDelPedido == EstadoPedido.Pendiente && (nuevoEstado == EstadoPedido.Asignado || nuevoEstado == EstadoPedido.Cancelado))
            {
                pedido.EstadoActualDelPedido = nuevoEstado;
                return true;
            }
            if (pedido.EstadoActualDelPedido == EstadoPedido.Asignado && nuevoEstado == EstadoPedido.Entregado)
            {
                pedido.EstadoActualDelPedido = nuevoEstado;
                return true;
            }
        }
        return false;
    }
    public double JornalACobrar(int idCadete)
    {
        return CantidadPedidosEntregados(idCadete) * PRECIO_ENTREGA;
    }

    public int CantidadPedidosEntregados(int idCadete)
    {
        int cantPedidos = 0;

        foreach (var pedido in listadoPedidos)
        {
            if (pedido.EstadoActualDelPedido == EstadoPedido.Entregado && pedido.Cadete != null && pedido.Cadete.Id == idCadete)
                cantPedidos++;
        }
        return cantPedidos;
    }
    public bool EliminarPedido(int numeroPedido)
    {
        var pedidoAEliminar = BuscarPedido(numeroPedido);
        if (pedidoAEliminar is null) return false;
        
        if (pedidoAEliminar.EstadoActualDelPedido == EstadoPedido.Cancelado || pedidoAEliminar.EstadoActualDelPedido == EstadoPedido.Pendiente)
        {
            listadoPedidos.Remove(pedidoAEliminar);
            return true;
        }
        return false;
    }
    public bool EliminarCadete(int idCadeteAEliminar)
    {
        var cadete = BuscarCadetePorId(idCadeteAEliminar);
        var pedidosDelCadete = new List<Pedido>();
        if (cadete is null) return false;
        foreach (var p in listadoPedidos)
        {
            if (p.Cadete != null && p.Cadete.Id == cadete.Id)
                pedidosDelCadete.Add(p);
        }
        Pedido tienePedidosEntregados = pedidosDelCadete.FirstOrDefault(p => p.EstadoActualDelPedido == EstadoPedido.Entregado);
        if (tienePedidosEntregados != null) return false;
        Pedido tienePedidosAsignados = pedidosDelCadete.FirstOrDefault(p => p.EstadoActualDelPedido == EstadoPedido.Asignado);
        if (tienePedidosAsignados != null) return false;
        listadoCadetes.Remove(cadete);
        return true;
    }
}