table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }
}

report 50100 MyObject
{
    ProcessingOnly = true;

    dataset
    {
    }

    requestpage
    {
        SourceTable = MyTable;

        procedure MyProcedure([|NameFilter: Text|])
        begin
            SetFilter(Name, NameFilter);
        end;
    }
}
