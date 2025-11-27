namespace FluentBuilderWithInheritence
{
    public class CarBuilder
    {
        protected readonly Car _car;
        public CarBuilder()
        {
            _car = new Car();
        }
        public CarBuilder WithId(string id)
        {
            _car.Id = id;
            return this;
        }
        public Car Build()
        {
            return _car;
        }
    }
}
