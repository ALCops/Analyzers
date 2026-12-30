enum 50100 ScanFailure
{
    value(0; None) { }
}

page 50100 MyPage
{
    layout
    {
        area(Content)
        {
            field(scanfailure; Reason) { }
        }
    }

    var
        Reason: Enum [|scanfailure|];
}