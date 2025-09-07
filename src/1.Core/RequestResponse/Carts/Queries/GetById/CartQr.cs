namespace testi.Core.RequestResponse.Carts.Queries.GetById;

public sealed class CartQr
{
    public int Id { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public List<CartItemQr> Items { get; set; }
}
