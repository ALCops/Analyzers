page 50100 MyPage
{
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            field(DateControl; [|DT2Date(Rec."My DateTime")|]) { }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "My Date"; Date) { }
        field(3; "My Time"; Time) { }
        field(4; "My DateTime"; DateTime) { }
    }
}
