page 50100 [|MyPage|]
{
    PageType = UserControlHost;

    layout
    {
        area(Content)
        {
            usercontrol(MyUserControl; MyControlAddIn)
            {
            }
        }
    }
}

controladdin MyControlAddIn
{
    procedure MyProcedure()
}