codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyQuery: Query MyQuery;
        [|SetterMode|]: Option "None","Allow deletion",Match;
        [|ArgumentMode|]: Option "None","Allow deletion",Match;
    begin
        MyQuery.TopNumberOfRows := SetterMode;
        MyQuery.TopNumberOfRows(ArgumentMode);
    end;
}

query 50100 MyQuery
{
    elements
    {
        dataitem(MyTable; MyTable)
        {
            column(EntryNo; "Entry No.") { }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
