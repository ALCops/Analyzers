namespace MyNs;

interface IFirst
{
}

interface "My Second"
{
}

interface IUnqualifiedChild extends [|IFirst|]
{
}

interface IQualifiedChild extends [|MyNs|].[|IFirst|]
{
}

interface IChildOfTwo extends [|IFirst|], [|MyNs|].[|"My Second"|]
{
}
