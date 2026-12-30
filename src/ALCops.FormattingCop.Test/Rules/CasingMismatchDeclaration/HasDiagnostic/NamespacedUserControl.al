namespace MyNs;

controladdin MyAddIn
{
}

page 50000 MyPage
{
    layout
    {
        area(Content)
        {
            usercontrol(Ctrl; [|myns|].MyAddIn) { }
            usercontrol(OtherCtrl; MyNs.[|myaddin|]) { }
        }
    }
}
