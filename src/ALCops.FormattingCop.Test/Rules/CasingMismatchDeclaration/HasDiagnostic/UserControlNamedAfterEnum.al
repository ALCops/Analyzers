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
            usercontrol(Scanner; [|ScanFailure|]) { }
        }
    }

    var
        // Correct: refers to the enum, not to the control add-in.
        Reason: Enum ScanFailure;
}
