[Table("orders")]
public class Order
{
    [PrimaryKey]           
    public int Id { get; set; }
    [Column("product_id")] 
    public int ProductId { get; set; }
    [Column("quantity")]   
    public int Quantity { get; set; }
    [Column("total")]      
    public decimal Total { get; set; }
    [Column("note")]       
    public string? Note { get; set; }
    [Column("placed_at")]  
    public DateTime PlacedAt { get; set; }
}