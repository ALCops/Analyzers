namespace MyNs;

interface IFoo
{
}

codeunit 50000 MyCodeunit implements [|myns|].IFoo
{
}

enum 50000 MyEnum implements MyNs.[|ifoo|]
{
    value(0; None)
    {
        Implementation = IFoo = MyCodeunit;
    }
}
