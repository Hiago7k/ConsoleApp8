Restaurante restaurante = new Restaurante();
Mesas mesa1 = new Mesas { NumeroDaMesa = 1 };
Mesas mesa2 = new Mesas { NumeroDaMesa = 2 };

// para fazer pedidos
Pedidos pedido1 = new Pedidos { Prato = "Lasanha", Quantidade = 2 };

restaurante.AdicionarMesa(mesa1);
restaurante.AdicionarMesa(mesa2);
restaurante.FazerPedido(pedido1);
Console.WriteLine("Mesas e pedidos adicionados ao restaurante com sucesso!");
restaurante.ListarMesa();
restaurante.ListarPedidos();