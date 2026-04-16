using BoschPizza.Models;

 namespace BoschPizza.Services;

 public static class ClienteService
 {
    static List<Cliente>? Clientes { get; }
    static int nextId = 3;

    //metodo construtor
    static ClienteService()
    {
        
    }

    //busca todos os itens da lista
    public static List<Cliente> GetAll() => Clientes;

    //busca itens por Id
    public static Cliente? Get(int id) => Clientes.FirstOrDefault(p => p.Id == id);

    //ADICIONAR NOVA PIZZA
    public static void Add(Cliente clientes)
    {
        clientes.Id = nextId++;
        Clientes.Add(clientes);
    }

    public static void Delete(int id)
    {
        var clientes = Get(id);
        if(clientes is null) return;
        Clientes.Remove(clientes);
    }

    public static void Update(Cliente clientes)
    {
        var index = Clientes.FindIndex(p => p.Id == clientes.Id);
        if (index == -1) return;
        Clientes[index] = clientes;
    }
 }
