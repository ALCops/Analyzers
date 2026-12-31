namespace MyPublisher.MyExtension.MyAppDomain;

interface IFirst
{
}

interface "My Second"
{
}

interface IUnqualifiedChild extends [|IFirst|]
{
}

interface IQualifiedChild extends [|MyPublisher|].[|MyExtension|].[|MyAppDomain|].[|IFirst|]
{
}

interface IChildOfTwo extends [|IFirst|], [|MyPublisher|].[|MyExtension|].[|MyAppDomain|].[|"My Second"|]
{
}
