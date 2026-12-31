namespace MyNs;

interface IFoo
{
}

interface IChild extends MyNs.IFoo, [|BadNs|].[|ifoo|]
{
}
