namespace MyNs;

interface IFoo
{
}

interface Impl
{
}

codeunit 50000 impl implements IFoo
{
}

enum 50000 MyEnum implements IFoo
{
    value(0; None)
    {
        Implementation = IFoo = [|MyNs|].[|impl|];
    }
    value(1; Unqualified)
    {
        Implementation = IFoo = [|impl|];
    }
}
