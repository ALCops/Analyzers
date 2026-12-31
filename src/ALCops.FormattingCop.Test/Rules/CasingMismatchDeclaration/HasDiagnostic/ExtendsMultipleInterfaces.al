interface IFirst
{
}

interface ISecond
{
}

interface IChild extends IFirst, [|isecond|]
{
}
