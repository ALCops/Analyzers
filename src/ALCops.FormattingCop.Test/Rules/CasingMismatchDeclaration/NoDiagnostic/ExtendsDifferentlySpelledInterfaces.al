namespace MyNs;

interface IFoo
{
}

interface IChild extends [|ifoo|], OtherNs.[|Ifoo|]
{
}
