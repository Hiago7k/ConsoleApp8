class Restaurante 
{

    // essa classe precisa ter mesas que podem ser reservadas
    List<Mesas> mesas = new List<Mesas>();
    List<Pedidos> pedidos = new List<Pedidos>();

    public void AdicionarMesa(Mesas mesa) 
    {
        mesas.Add(mesa);
    }

    public void FazerPedido(Pedidos pedido) 
    {
        pedidos.Add(pedido);
    }

    // agora precisamos de um metodo para listar as mesas

    public void ListarMesa()
    {
        foreach (var mesa in mesas) 
        {
            Console.WriteLine($"Mesa número: {mesa.NumeroDaMesa}");
        }
    }

    // agora precisamos de um metodo para listar os pedidos

    public void ListarPedidos()
    {
        foreach (var pedido in pedidos) 
        {
            Console.WriteLine($"Prato: {pedido.Prato}, Quantidade: {pedido.Quantidade}");
        }
    }


}

class Mesas 
{
    public int NumeroDaMesa { get; set; }
}

class Pedidos 
{
    List<Cardapios> cardapio = new List<Cardapios>();
    public string Prato { get; set; }
    public int Quantidade { get; set; }
}

class Cardapios 
{
    public string PratoPrincipal { get; set; }
    public string Acompanhamento { get; set; }
}