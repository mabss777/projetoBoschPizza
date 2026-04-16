using BoschPizza.Models;

 namespace BoschPizza.Services;

 public static class PizzaService
 {
    static List<Pizza>? Pizzas { get; }
    static int nextId = 3;

    //metodo construtor
    static PizzaService()
    {
    
    }

    //busca todos os itens da lista
    public static List<Pizza> GetAll() => Pizzas;

    //busca itens por Id
    public static Pizza? Get(int id) => Pizzas.FirstOrDefault(p => p.Id == id);

    //ADICIONAR NOVA PIZZA
    public static void Add(Pizza pizza)
    {
        pizza.Id = nextId++;
        Pizzas.Add(pizza);
    }

    public static void Delete(int id)
    {
        var pizza = Get(id);
        if(pizza is null) return;
        Pizzas.Remove(pizza);
    }

    public static void Update(Pizza pizza)
    {
        var index = Pizzas.FindIndex(p => p.Id == pizza.Id);
        if (index == -1) return;
        Pizzas[index] = pizza;
    }
 }
