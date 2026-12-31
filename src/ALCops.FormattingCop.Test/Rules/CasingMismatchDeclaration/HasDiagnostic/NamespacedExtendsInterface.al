namespace MyPublisher.MyExtension.MyAppDomain;

interface IParent
{
}

interface IChild extends MyPublisher.[|myextension|].MyAppDomain.[|iparent|]
{
}
