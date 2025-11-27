using FluentBuilderWithInheritence;

var tenant = new CarInfo()
    .WithType("Auto")
    .WithId("Car1")
    .Build();
