enum 50100 ScanFailure
{
    value(0; None) { }
}

controladdin scanfailure
{
}

page 50100 MyPage
{
    layout
    {
        area(Content)
        {
            usercontrol(Scanner; scanfailure) { }
        }
    }

    var
        // Correct: refers to the enum, not to the control add-in that shares the name.
        Reason: Enum [|ScanFailure|];
}
