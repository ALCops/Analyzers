namespace MyNs;

interface IParent
{
}

interface IChild extends [|myns|].[|iparent|]
{
}
