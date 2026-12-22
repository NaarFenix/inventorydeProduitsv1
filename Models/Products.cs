namespace  simpleinventorycopy.Models;
public class Produit
{
    public int ID {get;set;}

    public string Name {get;set;} = "";

    public string Category {get;set;}= "";

    public int Quantity {get; set;}

    public decimal UnitPrix {get;set;}
}