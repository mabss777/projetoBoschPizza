//onde nossa classe está organizada dentro do projeto
namespace BoschPizza.Models;

public class Pizza
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsGlutenFree { get; set; }

    //novo campo
    public decimal Price { get; set; }
}