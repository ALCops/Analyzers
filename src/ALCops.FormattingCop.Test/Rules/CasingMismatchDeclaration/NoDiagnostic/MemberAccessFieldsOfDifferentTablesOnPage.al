table 50100 First
{
    fields
    {
        field(1; Name; Text[50]) { }
    }
}

table 50101 Second
{
    fields
    {
        field(1; name; Text[50]) { }
    }
}


page 50100 MyPage
{
    SourceTable = First;

    layout
    {
        area(Content)
        {
            field(A; Rec.[|Name|]) { }
            field(B; SecondRecord.Name) { }
        }
    }

    var
        SecondRecord: Record Second;
}
