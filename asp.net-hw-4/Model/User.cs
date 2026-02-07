namespace asp.net_hw_4.Model
{
    public record class User(string Name, string Phone, int Age)
    {
        public Guid Id { get; init; } = Guid.NewGuid();
    }
}
