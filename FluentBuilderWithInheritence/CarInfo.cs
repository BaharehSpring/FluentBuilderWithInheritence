namespace FluentBuilderWithInheritence
{
    public class CarInfo :CarBuilder
    {
        public CarInfo WithType(string type)
        {
            var car = new Car();
            car.Type.TypeName = type;
            return this;           
        }
    }
}
