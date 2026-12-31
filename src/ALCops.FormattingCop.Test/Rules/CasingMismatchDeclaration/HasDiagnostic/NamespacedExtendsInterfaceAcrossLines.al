namespace MyPublisher.MyExtension.MyAppDomain;

interface IParent
{
}

interface IChild extends MyPublisher.MyExtension // the domain follows
    .MyAppDomain.[|iparent|]
{
}
