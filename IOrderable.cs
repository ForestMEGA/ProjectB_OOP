namespace ProjectA_OOP
{
    public interface IOrderable
    {
        string Title { get; set; }
        decimal Price { get; set; }
        string GetDescription();
    }
}
